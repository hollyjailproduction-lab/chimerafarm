using UnityEngine;
using UnityEngine.Localization.Settings;
using System.Collections;
using System.Linq;

public class LocalizationBootstrap : MonoBehaviour
{
    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        string saved = PlayerPrefs.GetString("Language", "");
        if (!string.IsNullOrEmpty(saved))
        {
            var locales = LocalizationSettings.AvailableLocales.Locales;
            var loc = locales.FirstOrDefault(l => l.Identifier.Code == saved);
            if (loc != null)
                LocalizationSettings.SelectedLocale = loc;
        }
    }
}