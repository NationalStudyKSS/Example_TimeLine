using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageSwitch : MonoBehaviour
{
    public void ChangeLanguage(string localCode)
    {
        StartCoroutine(SetLocalse(localCode));
    }

    IEnumerator SetLocalse(string localCode)
    {
        yield return LocalizationSettings.InitializationOperation;  // 로컬라이이제이션 시스템이 초기화 될때까지 대기

        var selectedLocale = LocalizationSettings.AvailableLocales.GetLocale(localCode);    // 로케일 코드로 로케일 검색

        // 로케일이 존재하면 설정, 없으면 경고 로그 출력
        if (selectedLocale != null)
        {
            LocalizationSettings.SelectedLocale = selectedLocale;
        }

        else
        {
            Debug.LogWarning($"Locale with code '{localCode}' not found.");
        }
    }
}