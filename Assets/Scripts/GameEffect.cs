using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;   // Volume

// GameManager 이벤트를 구독해서 카메라 흔들림, 파티클, 사운드, 포스트 프로세싱(Volume)을 담당
// 콤보가 높을수록 연출이 세진다 (cranked to 11)
public class GameEffects : MonoBehaviour
{
    [Header("카메라 흔들림")]
    public Camera cam;
    public float duckShake = 0.02f;
    public float wrongShake = 0.06f;
    public float feverShake = 0.15f;
    public float comboShakeBonus = 0.1f;     // 콤보 최대치에서 추가되는 세기
    public float shakeTime = 0.15f;

    [Header("콤보 연출 세기 기준")]
    public int comboForMaxIntensity = 30;    // 이 콤보에서 연출이 최대

    [Header("Volume (색수차, 왜곡 등을 담은 프로필)")]
    public Volume effectVolume;              // Global Volume, 평소 weight 0
    public float maxComboWeight = 0.5f;      // 콤보 최대일 때 weight (피버는 1)
    public float volumeSpeed = 4f;           // weight가 움직이는 속도

    [Header("파티클 (비워 둬도 됨)")]
    public ParticleSystem duckPuff;
    public int minPuff = 10;
    public int maxPuff = 60;

    GameManager gm;
    Vector3 camOrigin;
    Coroutine shakeRoutine;
    bool fever;
    bool ended;

    float Intensity => Mathf.Clamp01(gm.combo / (float)comboForMaxIntensity);

    void Start()
    {
        gm = GameManager.instance;
        if (cam == null) cam = Camera.main;
        camOrigin = cam.transform.localPosition;
        if (effectVolume) effectVolume.weight = 0f;

        gm.OnCommandHit += HandleHit;
        gm.OnWrongInput += HandleWrong;
        gm.OnDuckMade += HandleDuck;
        gm.OnFeverStart += HandleFeverStart;
        gm.OnFeverEnd += HandleFeverEnd;
        gm.OnGameEnd += HandleEnd;
    }

    void OnDestroy()
    {
        if (gm == null) return;
        gm.OnCommandHit -= HandleHit;
        gm.OnWrongInput -= HandleWrong;
        gm.OnDuckMade -= HandleDuck;
        gm.OnFeverStart -= HandleFeverStart;
        gm.OnFeverEnd -= HandleFeverEnd;
        gm.OnGameEnd -= HandleEnd;
    }

    void Update()
    {
        if (effectVolume == null) return;

        // 피버: 1 / 평소: 콤보에 비례 / 종료: 0
        float target = ended ? 0f : (fever ? 1f : Intensity * maxComboWeight);

        // timeScale 영향 안 받게 unscaled
        effectVolume.weight = Mathf.MoveTowards(
            effectVolume.weight, target, Time.unscaledDeltaTime * volumeSpeed);
    }

    void HandleHit(int remaining)
    {
        Play(SFXType.CommandHit, 1f + Intensity * 0.3f);
    }

    void HandleWrong()
    {
        Play(SFXType.Wrong, 1f);
        Shake(wrongShake);
    }

    void HandleDuck(int totalDucks)
    {
        float t = Intensity;
        Play(SFXType.DuckMade, 1f + t * 0.5f);              // 콤보가 높을수록 높은 음
        Shake(duckShake + comboShakeBonus * t);
        if (duckPuff) duckPuff.Emit(Mathf.RoundToInt(Mathf.Lerp(minPuff, maxPuff, t)));
    }

    void HandleFeverStart()
    {
        fever = true;
        Play(SFXType.FeverStart, 1f);
        Shake(feverShake);
    }

    void HandleFeverEnd()
    {
        fever = false;
    }

    void HandleEnd()
    {
        fever = false;
        ended = true;
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
            cam.transform.localPosition = camOrigin;
        }
        Play(SFXType.GameEnd, 1f);
    }

    void Play(SFXType type, float pitch)
    {
        if (SoundManager.Instance == null) return;
        SoundManager.Instance.PlaySFX(type, pitch);
    }

    void Shake(float power)
    {
        if (ended) return;   // 추가
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine(power));
    }

    IEnumerator ShakeRoutine(float power)
    {
        for (float t = 0f; t < shakeTime; t += Time.unscaledDeltaTime)
        {
            float fade = 1f - t / shakeTime;
            cam.transform.localPosition = camOrigin + Random.insideUnitSphere * power * fade;
            yield return null;
        }
        cam.transform.localPosition = camOrigin;
        shakeRoutine = null;
    }
}