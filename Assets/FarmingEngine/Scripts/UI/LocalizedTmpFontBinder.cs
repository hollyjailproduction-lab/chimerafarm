using UnityEngine;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedTmpFontBinder : MonoBehaviour
{
    [Header("Asset Table Font")]
    public string fontTable = "Fonts";
    public string fontKey = "MainFont";

    private TMP_Text tmp;
    private LocalizedTmpFont localizedFont;

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();
        localizedFont = new LocalizedTmpFont
        {
            TableReference = fontTable,
            TableEntryReference = fontKey
        };
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    void Start()
    {
        ApplyFont();
    }

    void OnLocaleChanged(Locale _)
    {
        ApplyFont();
    }

    private void ApplyFont()
    {
        if (tmp == null) return;

        var font = localizedFont.LoadAssetAsync();
        font.Completed += handle =>
        {
            if (handle.Result != null)
            {
                tmp.font = handle.Result;
                // Refresh material agar TMP tidak pink/kosong setelah ganti font
                if (tmp.fontMaterial != null && tmp.font != null)
                    tmp.fontMaterial = tmp.font.material;
                tmp.SetAllDirty();
            }
        };
    }
}