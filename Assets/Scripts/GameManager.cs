using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

public enum ArrowDir
{
    Up = 273,
    Down  = 274,
    Right = 275,
    Left = 276
}


public enum GamePhase
{
    GameStart,
    GetSnow,
    MakeCombo,
    InputCombo,
    MakeDuck,
    EndGame
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; set; }

    public GamePhase phase;

    [Header("게임 시작 전 카운트")]
    public int waitingTime = 3;
    [Header("게임시간")]
    public float curPlayTime;
    public int playTime = 180;
    [Header("콤보관련")]
    public int combo;
    public int maxDirCount = 7;
    public int duckCount;
    public int maxCombo;
    public int bestDucks;
    public bool isNewBest;
    public List<Vector3> duckTargets = new List<Vector3>();

    public Queue<int> dirs = new Queue<int>();

    public Animator duckMakerAnim;

    public GameObject SnowDuck;
    public Transform duckMovePoint;
    public Transform duckSpawnPoint;
    public float duckMoveSpeed = 5;

    [Header("피버타임 관련")]
    public bool isFever;
    public float curFeverTime;
    public int curFeverGauge;
    public int maxFeverGauge = 20;
    public float maxFeverTime = 8f;
    public float feverTimeScale = 1.5f;
    public int wrongGaugePenalty = 5;

    public UnityEvent<int> OnGameStarted;   //게임 시작 카운트다운
    public event Action<int[]> OnCommandCreated;
    public event Action<int> OnCommandHit;
    public event Action OnWrongInput;
    public event Action<int> OnComboChanged;
    public event Action<int, int> OnFeverGaugeChanged;
    public event Action<int> OnDuckMade;
    public event Action OnFeverStart;
    public event Action OnFeverEnd;
    public event Action OnGameEnd;

    private void Awake()
    {
        if(instance  == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1;
        curPlayTime = playTime;
        StartCoroutine(GameStart());
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if(Input.GetKeyUp(KeyCode.F5))
        {
            SceneManager.LoadScene(0);
        }

        if (phase == GamePhase.GameStart || phase == GamePhase.EndGame) return;

        curPlayTime -= Time.unscaledDeltaTime;
        if (curPlayTime <= 0f)
        {
            curPlayTime = 0f;
            EndGame();
            return;
        }

        if (isFever)
        {
            curFeverTime -= Time.unscaledDeltaTime;
            if (curFeverTime <= 0f) EndFever();
        }

        switch (phase)
        {
            case GamePhase.GetSnow:
                if (!isFever && curFeverGauge >= maxFeverGauge) StartFever();
                phase = GamePhase.MakeCombo;
                return;

            case GamePhase.MakeCombo:
                dirs.Clear();
                int commandCount = isFever ? 1 : Mathf.Min(maxDirCount, combo / 10 + 4);
                for (int i = 0; i < commandCount; i++)
                    dirs.Enqueue(UnityEngine.Random.Range((int)ArrowDir.Up, (int)ArrowDir.Left + 1));

                OnCommandCreated?.Invoke(dirs.ToArray());
                phase = GamePhase.InputCombo;
                return;

            case GamePhase.InputCombo:
                int playerInput = PlayerKey();
                if (playerInput != 0)
                {
                    if (playerInput == dirs.Peek())
                    {
                        dirs.Dequeue();
                        OnCommandHit?.Invoke(dirs.Count);
                    }
                    else
                    {
                        combo = 0;
                        if (!isFever)
                        {
                            curFeverGauge = Mathf.Max(curFeverGauge - wrongGaugePenalty, 0);
                            OnFeverGaugeChanged?.Invoke(curFeverGauge, maxFeverGauge);
                        }
                        OnComboChanged?.Invoke(combo);
                        OnWrongInput?.Invoke();
                        phase = GamePhase.MakeCombo;
                        return;
                    }
                }

                if (dirs.Count == 0)
                {
                    duckCount++;
                    combo++;
                    if (combo > maxCombo) maxCombo = combo;
                    OnComboChanged?.Invoke(combo);
                    if (!isFever)
                    {
                        curFeverGauge = Mathf.Min(curFeverGauge + 1, maxFeverGauge);
                        OnFeverGaugeChanged?.Invoke(curFeverGauge, maxFeverGauge);
                    }
                    phase = GamePhase.MakeDuck;
                    duckMakerAnim.SetTrigger("Make");
                }
                return;

            case GamePhase.MakeDuck:
                return;   // 애니메이션 이벤트의 MakeDuck()이 다음 페이즈로 넘김
        }
    }

    void StartFever()
    {
        isFever = true;
        curFeverTime = maxFeverTime;
        Time.timeScale = feverTimeScale;
        OnFeverStart?.Invoke();
    }

    void EndFever()
    {
        isFever = false;
        curFeverGauge = 0;
        Time.timeScale = 1f;
        OnFeverGaugeChanged?.Invoke(curFeverGauge, maxFeverGauge);
        OnFeverEnd?.Invoke();
    }

    void EndGame()
    {
        phase = GamePhase.EndGame;
        isFever = false;
        Time.timeScale = 1f;

        // 최고 콤보 저장
        bestDucks = PlayerPrefs.GetInt("BestDucks", 0);
        isNewBest = duckCount > bestDucks;
        if (isNewBest)
        {
            bestDucks = duckCount;
            PlayerPrefs.SetInt("BestDucks", bestDucks);
            PlayerPrefs.Save();
        }

        OnGameEnd?.Invoke();
    }

    // 오리 제작 애니메이션 이벤트에서 호출
    public void MakeDuck()
    {
        GameObject duck = Instantiate(SnowDuck, duckSpawnPoint.position, Quaternion.identity);
        Vector3 target = duckMovePoint.position + Vector3.up * (duckCount * 0.15f);
        duckTargets.Add(target);
        StartCoroutine(MoveDuck(duck,target));
        OnDuckMade?.Invoke(duckCount);
        if (phase != GamePhase.EndGame) phase = GamePhase.GetSnow;
    }

    IEnumerator MoveDuck(GameObject duck, Vector3 target)
    {
        Quaternion startRot = duck.transform.rotation;
        Quaternion targetRot = duckMovePoint.rotation;
        float total = Vector3.Distance(duck.transform.position, target);
        while (Vector3.Distance(duck.transform.position, target) > 0.01f)
        {
            duck.transform.position = Vector3.MoveTowards(
                duck.transform.position, target, duckMoveSpeed * Time.deltaTime);
            float remain = Vector3.Distance(duck.transform.position, target);
            float progress = total > 0.0001f ? 1f - remain / total : 1f;
            duck.transform.rotation = Quaternion.Slerp(startRot, targetRot, progress);
            yield return null;
        }
        duck.transform.position = target;
    }

    int PlayerKey()
    {
        KeyCode[] key = { KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow };
        foreach (KeyCode keyCode in key)
        {
            if (Input.GetKeyDown(keyCode)) return (int)keyCode;
        }
        return 0;
    }

    IEnumerator GameStart()
    {
        for (int i = waitingTime; i >= 1; i--)
        {
            OnGameStarted.Invoke(i);
            yield return new WaitForSeconds(1f);
        }
        phase = GamePhase.GetSnow;
    }
}