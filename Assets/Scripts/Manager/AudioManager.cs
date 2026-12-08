using System.Collections;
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

    [Header("Nombres de controles en escena (opcional)")]
    [SerializeField] private string backgroundSliderName = "BackgroundSlider";
    [SerializeField] private string fxSliderName = "FxSlider";
    [SerializeField] private string muteToggleName = "MuteToogle";

    [Header("Audio")]
    public AudioSource click;
    public AudioSource fxSource;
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
    }

    private void OnEnable()
    {
        SubscribeActionEvents();
        RegisterUIListeners();
    }

    private void OnDisable()
    {
        UnsubscribeActionEvents();
        RemoveUIListeners();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            RemoveUIListeners();
            UnsubscribeActionEvents();
        }
    }

    private void SubscribeActionEvents()
    {
        if (ActionManager.instance == null) return;

        ActionManager.instance.OnPlayerAttack -= HandleActionSound;
        ActionManager.instance.OnPlayerJump -= HandleActionSound;
        ActionManager.instance.OnEnemyAttack -= HandleActionSound;

        ActionManager.instance.OnPlayerAttack += HandleActionSound;
        ActionManager.instance.OnPlayerJump += HandleActionSound;
        ActionManager.instance.OnEnemyAttack += HandleActionSound;
    }

    private void UnsubscribeActionEvents()
    {
        if (ActionManager.instance == null) return;

        ActionManager.instance.OnPlayerAttack -= HandleActionSound;
        ActionManager.instance.OnPlayerJump -= HandleActionSound;
        ActionManager.instance.OnEnemyAttack -= HandleActionSound;
    }

    private void HandleActionSound(GameObject actor, AudioClip clip)
    {
        if (clip == null) return;

        if (fxSource != null)
        {
            fxSource.PlayOneShot(clip);
        }
        else if (click != null)
        {
            click.PlayOneShot(clip);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(ReconnectAfterSceneLoad());
    }

    private IEnumerator ReconnectAfterSceneLoad()
    {
        yield return null;
        SubscribeActionEvents();
        ReconnectSettingsUI();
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

        SubscribeActionEvents();
        ReconnectSettingsUI();
        Load();
    }

    public void ReconnectSettingsUI()
    {
        RemoveUIListeners();

        // Limpia referencias destruidas al cambiar de escena
        if (volumeBackground == null) volumeBackground = null;
        if (volumeFx == null) volumeFx = null;
        if (mute == null) mute = null;

        if (volumeBackground == null)
            volumeBackground = FindComponentByName<Slider>(backgroundSliderName);

        if (volumeFx == null)
            volumeFx = FindComponentByName<Slider>(fxSliderName);

        if (mute == null)
            mute = FindComponentByName<Toggle>(muteToggleName);

        RegisterUIListeners();
    }

    private T FindComponentByName<T>(string targetName) where T : Component
    {
        if (string.IsNullOrEmpty(targetName)) return null;

        T[] allComponents = Resources.FindObjectsOfTypeAll<T>();
        for (int i = 0; i < allComponents.Length; i++)
        {
            T comp = allComponents[i];
            if (comp == null) continue;
            if (!comp.gameObject.scene.IsValid()) continue; // Ignora prefabs de proyecto
            if (comp.gameObject.name == targetName)
                return comp;
        }

        return null;
    }

    private void RegisterUIListeners()
    {
        RemoveUIListeners();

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
        if (!isMuted && mixer != null)
            mixer.SetFloat("AudioBackground", vol);

        if (!isLoading) Save();
    }

    public void ChangeVolumenFx(float vol)
    {
        if (!isMuted && mixer != null)
            mixer.SetFloat("AudioFx", vol);

        if (!isLoading) Save();
    }

    private void ApplyMixerVolumes()
    {
        if (mixer == null) return;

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

        if (volumeBackground != null) volumeBackground.SetValueWithoutNotify(bg);
        if (volumeFx != null) volumeFx.SetValueWithoutNotify(fx);
        if (mute != null) mute.SetIsOnWithoutNotify(isMuted);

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
