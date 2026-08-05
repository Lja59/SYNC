using UnityEngine;
using UnityEngine.Audio;

public sealed class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioMixer mixer;

    private const string MasterKey = "MasterVolume";
    private const string MusicKey = "MusicVolume";
    private const string UIKey = "UIVolume";
    private const string SfxKey = "SFXVolume";

    private const float MinDb = -80f;
    private const float MaxDb = 0f;


    public float MasterVolume => PlayerPrefs.GetFloat(MasterKey, 0f);
    public float MusicVolume => PlayerPrefs.GetFloat(MusicKey, 0f);
    public float UIVolume => PlayerPrefs.GetFloat(UIKey, 0f);
    public float SfxVolume => PlayerPrefs.GetFloat(SfxKey, 0f);


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        LoadSettings();
    }
    private void LoadSettings()
    {
        SetMasterVolume(MasterVolume);
        SetMusicVolume(MusicVolume);
        SetUIVolume(UIVolume);
        SetSfxVolume(SfxVolume);
    }
    public void SetMasterVolume(float db)
    {
        db = ClampDb(db);
        Save(MasterKey, db);
        mixer.SetFloat("Master", db);
    }
    public void SetMusicVolume(float db)
    {
        db = ClampDb(db);
        Save(MusicKey, db);
        mixer.SetFloat("Music", db);
    }
    public void SetUIVolume(float db)
    {
        db = ClampDb(db);
        Save(UIKey, db);
        mixer.SetFloat("UI", db);
    }
    public void SetSfxVolume(float db)
    {
        db = ClampDb(db);
        Save(SfxKey, db);
        mixer.SetFloat("SFX", db);
    }
    private static float ClampDb(float db)
    {
        return Mathf.Clamp(db, MinDb, MaxDb);
    }
    private static void Save(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }
}