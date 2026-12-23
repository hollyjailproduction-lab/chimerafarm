using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using FarmingEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;
public class SettingsPanel : UIPanel 
{
    [Header("Music Settings")]
    public Slider musicSlider;
    public Image musicIcon;
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    [Header("SFX Settings")]
    public Slider sfxSlider;
    public Image sfxIcon;
    public Sprite sfxOnSprite;
    public Sprite sfxOffSprite;

    [Header("Buttons")]
    public Button closeButton;
    public Button resetButton;

    [Header("Audio Feedback (Test Sound)")]
    public AudioClip test_sound;

    [Header("Language")]
    public TMP_Dropdown languageDropdown;

    private static SettingsPanel instance;
    private CanvasGroup canvasGroup;
    private AudioSource testAudioSource;

    private float lastMusicVolume = 1f;
    private float lastSfxVolume = 1f;
    private bool languageInitialized;

    protected override void Awake()
    {
        base.Awake();
        instance = this;

        canvasGroup = GetComponent<CanvasGroup>();

        testAudioSource = gameObject.AddComponent<AudioSource>();
        testAudioSource.playOnAwake = false;
    }

    protected override void Start()
    {
        base.Start();

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseSettings);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetToDefault);

        float currentMusic = PlayerData.Get().music_volume;
        float currentSfx = PlayerData.Get().sfx_volume;

        if (musicSlider != null)
        {
            musicSlider.value = currentMusic;
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
            UpdateMusicIcon(currentMusic);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = currentSfx;
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            UpdateSfxIcon(currentSfx);
        }

        // Tunggu Localization siap sebelum isi dropdown
        var op = LocalizationSettings.InitializationOperation;
        if (op.IsDone)
            InitLanguageDropdown();
        else
            op.Completed += _ => InitLanguageDropdown();
    }
    /*
    private IEnumerator InitLanguageDropdownRoutine()
    {
        Debug.Log("[Settings] Menunggu Localization siap...");
        yield return LocalizationSettings.InitializationOperation;
        Debug.Log("[Settings] Localization siap, isi dropdown...");
        InitLanguageDropdown();
    }
    */


    public override void Show(bool instant = false)
    {
        base.Show(instant);

        if (canvasGroup != null)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (!languageInitialized && LocalizationSettings.InitializationOperation.IsDone)
            InitLanguageDropdown();
        else
            SyncLanguageDropdownSelection();
    }

    public override void Hide(bool instant = false)
    {
        base.Hide(instant);

        if (canvasGroup != null)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnMusicChanged(float value)
    {
        PlayerData.Get().music_volume = value;
        TheAudio.Get()?.RefreshVolume();
        UpdateMusicIcon(value);
    }

    public void OnSfxChanged(float value)
    {
        PlayerData.Get().sfx_volume = value;
        TheAudio.Get()?.RefreshVolume();
        UpdateSfxIcon(value);
    }

    public void OnClickMusicMute()
    {
        if (PlayerData.Get().music_volume > 0.01f)
        {
            lastMusicVolume = PlayerData.Get().music_volume;
            if (musicSlider != null) musicSlider.value = 0f;
        }
        else
        {
            float restoreVol = lastMusicVolume > 0.01f ? lastMusicVolume : 1f;
            if (musicSlider != null) musicSlider.value = restoreVol;
        }
    }

    public void OnClickSfxMute()
    {
        if (PlayerData.Get().sfx_volume > 0.01f)
        {
            lastSfxVolume = PlayerData.Get().sfx_volume;
            if (sfxSlider != null) sfxSlider.value = 0f;
        }
        else
        {
            float restoreVol = lastSfxVolume > 0.01f ? lastSfxVolume : 1f;
            if (sfxSlider != null) sfxSlider.value = restoreVol;
        }
    }

    public void PlayTestSound(bool isMusicSlider)
    {
        if (test_sound != null && testAudioSource != null)
        {
            float currentVolume = isMusicSlider
                ? PlayerData.Get().music_volume
                : PlayerData.Get().sfx_volume;

            testAudioSource.PlayOneShot(test_sound, currentVolume);
        }
    }

    private void UpdateMusicIcon(float value)
    {
        if (musicIcon != null)
            musicIcon.sprite = (value <= 0.01f) ? musicOffSprite : musicOnSprite;
    }

    private void UpdateSfxIcon(float value)
    {
        if (sfxIcon != null)
            sfxIcon.sprite = (value <= 0.01f) ? sfxOffSprite : sfxOnSprite;
    }

    private void InitLanguageDropdown()
    {
        
        if (languageInitialized || languageDropdown == null) return;

        var locales = LocalizationSettings.AvailableLocales.Locales;
        if (locales == null || locales.Count == 0)
        {
            Debug.LogWarning("[Settings] Tidak ada locale di Localization Settings!");
            return;
        }
        languageInitialized = true;

        List<string> options = locales.Select(l => GetShortLocaleName(l)).ToList();

        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(options);

        string savedCode = PlayerPrefs.GetString("Language", "");
        Locale selected = LocalizationSettings.SelectedLocale;

        if (!string.IsNullOrEmpty(savedCode))
        {
            Locale saved = locales.FirstOrDefault(l => l.Identifier.Code == savedCode);
            if (saved != null)
                selected = saved;
        }

        int index = locales.IndexOf(selected);
        if (index >= 0)
            languageDropdown.value = index;

        // Paksa label atas dropdown refresh
        languageDropdown.RefreshShownValue();

        languageDropdown.onValueChanged.RemoveAllListeners();
        languageDropdown.onValueChanged.AddListener(OnLanguageChanged);

        Debug.Log($"[Settings] Dropdown terisi {options.Count} bahasa.");
    }

    private string GetShortLocaleName(Locale locale)
    {
        if (locale == null) return "";

        string name = locale.LocaleName;

        // Potong bagian "(id)", "(en-US)", "(Simplified)", "(United States)", dll.
        int bracketIndex = name.IndexOf(" (");
        if (bracketIndex > 0)
            name = name.Substring(0, bracketIndex);

        return name.Trim();
    }

    private void SyncLanguageDropdownSelection()
    {
        if (languageDropdown == null) return;

        var locales = LocalizationSettings.AvailableLocales.Locales;
        if (locales == null || locales.Count == 0) return;

        int index = locales.IndexOf(LocalizationSettings.SelectedLocale);
        if (index >= 0)
            languageDropdown.SetValueWithoutNotify(index);
    }

    private void OnLanguageChanged(int index)
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        if (index < 0 || index >= locales.Count) return;

        Locale loc = locales[index];
        LocalizationSettings.SelectedLocale = loc;

        PlayerPrefs.SetString("Language", loc.Identifier.Code);
        PlayerPrefs.Save();
    }

    public void ResetToDefault()
    {
        if (musicSlider != null) musicSlider.value = 1f;
        if (sfxSlider != null) sfxSlider.value = 1f;
    }

    public void CloseSettings()
    {
        Hide();
    }

    public static SettingsPanel Get() { return instance; }
}