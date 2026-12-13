using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GameUI : MonoBehaviour
{
    [Header("커맨드 화살표")]
    public RectTransform arrowContainer;   // Horizontal Layout Group 붙은 부모
    public Image arrowPrefab;              // 오른쪽을 향한 화살표 이미지
    public Color normalColor = Color.white;
    public Color hitColor = new Color(1f, 1f, 1f, 0.25f);

    [Header("텍스트 (TextMeshPro)")]
    public TMP_Text countdownText;
    public TMP_Text timerText;
    public TMP_Text comboText;
    public TMP_Text duckText;

    [Header("피버 게이지 (Slider, Min 0 / Max 1)")]
    public Slider feverGauge;
    public Color gaugeColor = new Color(0.4f, 0.8f, 1f);
    public Color feverColor = new Color(1f, 0.5f, 0.1f);

    [Header("콤보 텍스트 펀치")]
    public float punchScale = 1.4f;
    public float punchRecover = 10f;

    GameManager gm;
    Image gaugeFill;   // 슬라이더 Fill 이미지 (색 변경용)
    readonly List<Image> arrows = new List<Image>();
    bool goShown;

    void Start()
    {
        gm = GameManager.instance;

        if (feverGauge)
        {
            feverGauge.interactable = false;
            feverGauge.minValue = 0f;
            feverGauge.maxValue = 1f;
            if (feverGauge.fillRect) gaugeFill = feverGauge.fillRect.GetComponent<Image>();
        }

        gm.OnCommandCreated += ShowCommand;
        gm.OnCommandHit += MarkHit;
        gm.OnComboChanged += UpdateCombo;
        gm.OnDuckMade += UpdateDuck;
        gm.OnGameEnd += HandleEnd;
        gm.OnGameStarted.AddListener(ShowCountdown);

        if (comboText) comboText.text = "";
        if (duckText) duckText.text = "Total : 0";
        if (arrowContainer) arrowContainer.gameObject.SetActive(true);
    }

    void OnDestroy()
    {
        if (gm == null) return;
        gm.OnCommandCreated -= ShowCommand;
        gm.OnCommandHit -= MarkHit;
        gm.OnComboChanged -= UpdateCombo;
        gm.OnDuckMade -= UpdateDuck;
        gm.OnGameEnd -= HandleEnd;
        gm.OnGameStarted.RemoveListener(ShowCountdown);
    }

    void Update()
    {
        // 카운트다운이 끝나 게임이 시작되면 GO! 표시
        if (!goShown && gm.phase != GamePhase.GameStart)
        {
            goShown = true;
            StartCoroutine(GoRoutine());
        }

        // 남은 시간
        if (timerText)
        {
            int s = Mathf.CeilToInt(gm.curPlayTime);
            timerText.text = $"{s / 60}:{s % 60:00}";
        }

        // 피버 게이지: 평소엔 모인 양, 피버 중엔 남은 시간이 줄어듦
        if (feverGauge)
        {
            if (gm.isFever)
            {
                feverGauge.value = gm.curFeverTime / gm.maxFeverTime;
                if (gaugeFill) gaugeFill.color = feverColor;
            }
            else
            {
                feverGauge.value = gm.curFeverGauge / (float)gm.maxFeverGauge;
                if (gaugeFill) gaugeFill.color = gaugeColor;
            }
        }

        if (comboText)
        {
            comboText.transform.localScale = Vector3.Lerp(
                comboText.transform.localScale, Vector3.one, Time.unscaledDeltaTime * punchRecover);
        }
    }

    void ShowCommand(int[] dirs)
    {
        foreach (var a in arrows) Destroy(a.gameObject);
        arrows.Clear();

        foreach (int d in dirs)
        {
            Image img = Instantiate(arrowPrefab, arrowContainer);
            img.color = normalColor;
            img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, DirToAngle(d));
            arrows.Add(img);
        }
    }

    void MarkHit(int remaining)
    {
        int hit = arrows.Count - remaining;
        for (int i = 0; i < hit && i < arrows.Count; i++)
            arrows[i].color = hitColor;
    }

    float DirToAngle(int keyCode)
    {
        switch ((ArrowDir)keyCode)
        {
            case ArrowDir.Right: return 0f;
            case ArrowDir.Up: return 90f;
            case ArrowDir.Left: return 180f;
            case ArrowDir.Down: return 270f;
        }
        return 0f;
    }

    void ShowCountdown(int n)
    {
        if (!countdownText) return;
        countdownText.gameObject.SetActive(true);
        countdownText.text = n.ToString();
    }

    IEnumerator GoRoutine()
    {
        if (!countdownText) yield break;
        countdownText.gameObject.SetActive(true);
        countdownText.text = "GO!";
        yield return new WaitForSecondsRealtime(0.6f);
        countdownText.gameObject.SetActive(false);
    }

    void UpdateCombo(int combo)
    {
        if (!comboText) return;
        comboText.text = combo > 0 ? $"{combo} COMBO" : "";
        comboText.transform.localScale = Vector3.one * punchScale;
    }

    void UpdateDuck(int total)
    {
        if (duckText) duckText.text = "Total : " + total.ToString();
    }

    void HandleEnd()
    {
        if (arrowContainer) arrowContainer.gameObject.SetActive(false);
    }
}