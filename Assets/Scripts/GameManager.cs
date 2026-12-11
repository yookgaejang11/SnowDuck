using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArrowDir
{
    Up,Down,Left,Right
}


public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; set; }

    float time;
    public float moveTime = 0.2f;

    [Header("게임 시작 전 카운트")]
    public int waitingTime;
    [Header("게임시간")]
    public float curPlayTime;
    public int playTime = 300;
    [Header("콤보관련")]
    public int combo;
    public int arrowCount;
    public int duckPlusCombo = 2;
    public int duckPlusCount = 2;

    public List<ArrowDir> dirs;

    public GameObject DuckMaker;
    public Animator duckMakerAnim;

    public Transform SnowPullPos;

    public GameObject SnowDuck;
    public Transform duckMovePoint;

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
        StartCoroutine(GameStart());
    }

    void Update()
    {
        curPlayTime += Time.deltaTime;
    }

    IEnumerator GameStart()
    {
        for(int i = waitingTime; i >= 1; i--)
        {
            //숫자 UI
            yield return new WaitForSeconds(1f);
        }
        while(curPlayTime > playTime)
        {
            while(Vector3.Distance(DuckMaker.transform.position, SnowPullPos.transform.position) < 0.01f)
            {
                time += Time.deltaTime;
                DuckMaker.transform.position = Vector3.Lerp(DuckMaker.transform.position, SnowPullPos.position, time / moveTime);
                DuckMaker.transform.rotation = Quaternion.Slerp(DuckMaker.transform.rotation, SnowPullPos.rotation, time / moveTime);

                yield return null;
            }
            duckMakerAnim.SetTrigger("Close");
            yield return null;
        }
        yield return null;
    }
}
