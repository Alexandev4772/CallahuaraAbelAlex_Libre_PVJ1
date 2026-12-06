using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Options")]
    public Slider volumeBackground;
    public AudioMixer mixer;
    public static AudioManager instance { get; private set; }

    public void Start()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        }
        else
        {
            Load();
        }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

        volumeBackground.onValueChanged.AddListener(ChangeVolumenBackground);
    }

    public void ChangeVolumenBackground(float vol)
    {
        mixer.SetFloat("AudioBackground", vol);
        Save();
    }
    
    public void Load()
    {
        volumeBackground.value = PlayerPrefs.GetFloat("musicVolume");
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", volumeBackground.value);
    }

}
