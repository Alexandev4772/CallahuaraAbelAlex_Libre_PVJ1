using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header("Options")]
    public Slider volumeBackground;
    public Slider volumeFx;
    public Toggle mute;
    public AudioSource click;
    public AudioMixer mixer;
    public static AudioManager instance { get; private set; }

    private const string MusicVolumeKey = "musicVolume";
    private const string FxVolumeKey = "fxVolume";
    private const string MuteKey = "isMuted";

    private bool isMuted;
    private bool isLoading;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        RegisterUIListeners();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            RemoveUIListeners();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshUIReferences();
        Load();
    }

    public void Start()
    {
        if (!PlayerPrefs.HasKey(MusicVolumeKey))
            PlayerPrefs.SetFloat(MusicVolumeKey, volumeBackground != null ? volumeBackground.value : 0f);

        if (!PlayerPrefs.HasKey(FxVolumeKey))
            PlayerPrefs.SetFloat(FxVolumeKey, volumeFx != null ? volumeFx.value : 0f);

        if (!PlayerPrefs.HasKey(MuteKey))
            PlayerPrefs.SetInt(MuteKey, 0);

        RefreshUIReferences();
        Load();
    }

    private void RegisterUIListeners()
    {
        if (volumeBackground != null)
            volumeBackground.onValueChanged.AddListener(ChangeVolumenBackground);

        if (volumeFx != null)
            volumeFx.onValueChanged.AddListener(ChangeVolumenFx);

        if (mute != null)
            mute.onValueChanged.AddListener(OnMuteToggleChanged);
    }

    private void RemoveUIListeners()
    {
        if (volumeBackground != null)
            volumeBackground.onValueChanged.RemoveListener(ChangeVolumenBackground);

        if (volumeFx != null)
            volumeFx.onValueChanged.RemoveListener(ChangeVolumenFx);

        if (mute != null)
            mute.onValueChanged.RemoveListener(OnMuteToggleChanged);
    }

    private void RefreshUIReferences()
    {
        RemoveUIListeners();

        // Busca los controles de la escena actual si quedaron destruidos o sin asignar
        if (volumeBackground == null)
        {
            GameObject bgObj = GameObject.Find("BackgroundSlider");
            if (bgObj != null) volumeBackground = bgObj.GetComponent<Slider>();
        }

        if (volumeFx == null)
        {
            GameObject fxObj = GameObject.Find("FxSlider");
            if (fxObj != null) volumeFx = fxObj.GetComponent<Slider>();
        }

        if (mute == null)
        {
            GameObject muteObj = GameObject.Find("MuteToogle");
            if (muteObj != null) mute = muteObj.GetComponent<Toggle>();
        }

        RegisterUIListeners();
    }

    private void OnMuteToggleChanged(bool muted)
    {
        isMuted = muted;
        ApplyMixerVolumes();
        if (!isLoading) Save();
    }

    public void Mute()
    {
        isMuted = !isMuted;
        if (mute != null && mute.isOn != isMuted)
            mute.isOn = isMuted;

        ApplyMixerVolumes();
        Save();
    }

    public void ChangeVolumenBackground(float vol)
    {
        if (!isMuted)
            mixer.SetFloat("AudioBackground", vol);

        if (!isLoading) Save();
    }

    public void ChangeVolumenFx(float vol)
    {
        if (!isMuted)
            mixer.SetFloat("AudioFx", vol);

        if (!isLoading) Save();
    }

    private void ApplyMixerVolumes()
    {
        if (isMuted)
        {
            mixer.SetFloat("AudioBackground", -80f);
            mixer.SetFloat("AudioFx", -80f);
        }
        else
        {
            float bgVal = volumeBackground != null ? volumeBackground.value : PlayerPrefs.GetFloat(MusicVolumeKey, 0f);
            float fxVal = volumeFx != null ? volumeFx.value : PlayerPrefs.GetFloat(FxVolumeKey, 0f);

            mixer.SetFloat("AudioBackground", bgVal);
            mixer.SetFloat("AudioFx", fxVal);
        }
    }

    public void Load()
    {
        isLoading = true;

        float bg = PlayerPrefs.GetFloat(MusicVolumeKey, 0f);
        float fx = PlayerPrefs.GetFloat(FxVolumeKey, 0f);
        isMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;

        if (volumeBackground != null) volumeBackground.value = bg;
        if (volumeFx != null) volumeFx.value = fx;
        if (mute != null) mute.isOn = isMuted;

        isLoading = false;
        ApplyMixerVolumes();
    }

    public void Save()
    {
        if (volumeBackground != null)
            PlayerPrefs.SetFloat(MusicVolumeKey, volumeBackground.value);

        if (volumeFx != null)
            PlayerPrefs.SetFloat(FxVolumeKey, volumeFx.value);

        PlayerPrefs.SetInt(MuteKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void PlayClick()
    {
        if (click != null && click.clip != null)
        {
            click.PlayOneShot(click.clip);
        }
    }
}
