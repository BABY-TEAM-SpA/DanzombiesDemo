using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using TMPro;

public class UI_LanguageDropdowCtrl : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    private void Start()
    {
        var init = LocalizationSettings.InitializationOperation;
        if (init.IsDone) SetupDropdown();
        else init.Completed += _ => SetupDropdown();
    }

    private void SetupDropdown()
    {
        var options = new List<TMP_Dropdown.OptionData>();
        int selected = 0;
        var locales = LocalizationSettings.AvailableLocales.Locales;

        for (int i = 0; i < locales.Count; ++i)
        {
            if (LocalizationSettings.SelectedLocale == locales[i]) selected = i;
            options.Add(new TMP_Dropdown.OptionData(locales[i].LocaleName));
        }

        dropdown.options = options;
        dropdown.SetValueWithoutNotify(selected);
        dropdown.onValueChanged.AddListener(index => LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index]);
    }
}

