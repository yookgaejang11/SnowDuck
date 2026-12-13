using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public class SFXData
{
    public SFXType type;
    public AudioClip clip;
}

public enum SFXType
{
    CommandHit,   // 커맨드 한 칸 맞출 때
    DuckMade,     // 오리 생성
    Wrong,        // 틀림
    FeverStart,   // 피버 시작
    GameEnd,      // 게임 종료
    Countdown,    // 3, 2, 1
    Go            // GO!
}


public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public List<AudioClip> bgmClips = new List<AudioClip>();

    [Header("UI Sliders")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    [Header("SFX Clips")]
    public List<SFXData> sfxList = new List<SFXData>();
    private Dictionary<SFXType, AudioClip> sfxDict = new Dictionary<SFXType, AudioClip>();

    [Header("피버 BGM")]
    public AudioClip feverBgmClip;

    private float bgmVolume = 1f;
    private float sfxVolume = 1f;

    private void Awake()
    {
        // 중복 매니저는 바로 파괴하고 아래 코드를 실행하지 않음
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;

        foreach (var sfx in sfxList)
        {
            if (!sfxDict.ContainsKey(sfx.type))
                sfxDict.Add(sfx.type, sfx.clip);
        }

        bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        ApplyVolume();
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void ApplyVolume()
    {
        if (bgmSource != null) bgmSource.volume = bgmVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume;
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = value;
        if (bgmSource != null) bgmSource.volume = value;
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
        if (sfxSource != null) sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    // 기본 재생 (피치 1)
    public void PlaySFX(SFXType type)
    {
        PlaySFX(type, 1f);
    }

    // 피치를 지정해서 재생 (콤보가 높을수록 높은 음 등)
    public void PlaySFX(SFXType type, float pitch)
    {
        if (sfxSource == null) return;
        if (!sfxDict.TryGetValue(type, out AudioClip clip) || clip == null) return;

        sfxSource.pitch = pitch;
        // 볼륨은 sfxSource.volume에 이미 적용되어 있으므로 PlayOneShot에는 따로 안 곱함
        sfxSource.PlayOneShot(clip);
    }

    AudioClip GetSceneBgm()
    {
        int index = SceneManager.GetActiveScene().buildIndex;
        if (index < 0 || index >= bgmClips.Count) return null;
        return bgmClips[index];
    }

    public void PlayBgm()
    {
        AudioClip target = GetSceneBgm();
        if (bgmSource == null || target == null) return;

        // 같은 곡이 이미 재생 중이면 다시 시작하지 않음 (다시 하기, 중복 호출 대비)
        if (bgmSource.clip == target && bgmSource.isPlaying) return;

        bgmSource.clip = target;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // 피버 BGM 전환: 피버 중엔 피버 곡, 끝나면 원래 씬 곡으로
    public void SetFeverBgm(bool on)
    {
        if (bgmSource == null || feverBgmClip == null) return;

        AudioClip target = on ? feverBgmClip : GetSceneBgm();
        if (target == null || bgmSource.clip == target) return;

        bgmSource.clip = target;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    private void Start()
    {
        if (instance != this) return;

        TryFindSliders();
        PlayBgm();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryFindSliders();
        PlayBgm();
    }

    private void TryFindSliders()
    {
        var allSliders = Resources.FindObjectsOfTypeAll<Slider>();

        foreach (var slider in allSliders)
        {
            if (!slider.gameObject.scene.IsValid()) continue;   // 프리팹 에셋 제외

            if (slider.CompareTag("bgmSlider"))
                bgmSlider = slider;
            else if (slider.CompareTag("sfxSlider"))
                sfxSlider = slider;
        }

        if (bgmSlider != null)
        {
            bgmSlider.value = bgmVolume;
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfxVolume;
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    public static SoundManager Instance
    {
        get { return instance; }
    }
}