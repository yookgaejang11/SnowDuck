using System.Collections;
using UnityEngine;
using TMPro;

public class ResultSequence : MonoBehaviour
{
    [Header("카메라")]
    public Camera cam;
    [Tooltip("DuckMovePoint 기준 카메라 위치. x,z는 DuckMovePoint의 로컬 축, y는 보는 높이에 더해지는 값")]
    public Vector3 viewOffset = new Vector3(0f, 0.5f, -3f);
    public float moveToStartTime = 1f;
    public float topMargin = 0.3f;
    public float focusOffset = -0.15f;

    [Header("타이밍")]
    public float startDelay = 1f;
    public float secondsPerDuck = 0.05f;
    public float minAscendTime = 2f;
    public float maxAscendTime = 8f;

    [Header("UI")]
    public GameObject[] hideOnResult;
    public TMP_Text duckCountText;
    public TMP_Text maxComboText;
    public TMP_Text bestComboText;
    public GameObject newBestObject;

    GameManager gm;
    bool running;

    void Start()
    {
        gm = GameManager.instance;
        if (cam == null) cam = Camera.main;

        if (duckCountText) duckCountText.gameObject.SetActive(false);
        if (maxComboText) maxComboText.gameObject.SetActive(false);
        if (bestComboText) bestComboText.gameObject.SetActive(false);
        if (newBestObject) newBestObject.SetActive(false);

        gm.OnGameEnd += HandleEnd;
    }

    void OnDestroy()
    {
        if (gm != null) gm.OnGameEnd -= HandleEnd;
    }

    void HandleEnd()
    {
        if (running) return;
        running = true;
        StartCoroutine(Run());
    }

    void GetPose(float focusY, out Vector3 pos, out Quaternion rot)
    {
        Transform p = gm.duckMovePoint;
        Vector3 flat = p.TransformPoint(new Vector3(viewOffset.x, 0f, viewOffset.z));
        pos = new Vector3(flat.x, focusY + focusOffset + viewOffset.y, flat.z);


        Vector3 dir = new Vector3(p.position.x - flat.x, 0f, p.position.z - flat.z);
        rot = dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : cam.transform.rotation;
    }

    IEnumerator Run()
    {
        foreach (var o in hideOnResult) if (o) o.SetActive(false);

        yield return new WaitForSecondsRealtime(startDelay);

        var targets = gm.duckTargets;
        int total = targets.Count;
        float startY = gm.duckMovePoint.position.y;
        float topY = startY;
        foreach (var t in targets) if (t.y > topY) topY = t.y;

        if (duckCountText)
        {
            duckCountText.gameObject.SetActive(true);
            duckCountText.text = "0";
        }

        Vector3 p0 = cam.transform.position;
        Quaternion r0 = cam.transform.rotation;
        GetPose(startY, out Vector3 p1, out Quaternion r1);

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / Mathf.Max(0.01f, moveToStartTime))
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(p0, p1, k), Quaternion.Slerp(r0, r1, k));
            yield return null;
        }
        cam.transform.SetPositionAndRotation(p1, r1);

        if (total > 0)
        {
            float duration = Mathf.Clamp(total * secondsPerDuck, minAscendTime, maxAscendTime);
            float endY = topY + topMargin;
            int shown = 0;

            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
            {
                float focusY = Mathf.Lerp(startY, endY, t);
                GetPose(focusY, out Vector3 pos, out Quaternion rot);
                cam.transform.SetPositionAndRotation(pos, rot);

                while (shown < total && targets[shown].y <= focusY + focusOffset) shown++;
                if (duckCountText) duckCountText.text = shown.ToString();
                yield return null;
            }

            GetPose(endY, out Vector3 endPos, out Quaternion endRot);
            cam.transform.SetPositionAndRotation(endPos, endRot);
        }

        if (duckCountText) duckCountText.text = total.ToString();   // 마지막은 정확한 값으로
        yield return new WaitForSecondsRealtime(0.6f);

        if (maxComboText)
        {
            maxComboText.gameObject.SetActive(true);
            maxComboText.text = $"MAX COMBO  {gm.maxCombo}";
            yield return StartCoroutine(Pop(maxComboText.transform));
        }

        if (bestComboText)
        {
            bestComboText.gameObject.SetActive(true);
            bestComboText.text = $"BEST  {gm.bestDucks}";
        }
        if (newBestObject) newBestObject.SetActive(gm.isNewBest);
    }

    IEnumerator Pop(Transform target)
    {
        const float time = 0.35f;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / time)
        {
            target.localScale = Vector3.one * Mathf.Lerp(2f, 1f, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}