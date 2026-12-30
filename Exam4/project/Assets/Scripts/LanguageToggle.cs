using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
public class LanguageToggle : MonoBehaviour
{
    [Header("UI References")]
    public Button toggleButton;
    public Text buttonLabel;
    public LoadingSequence loadingSequence;

    [Header("Languages")]
    public string englishLanguage = "English";
    public string chineseLanguage = "Chinese";
    public string englishCode = "en";
    public string chineseCode = "zh";

    private const string SavedLanguageKey = "I2 Language";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetStartupLanguagePreference()
    {
        PersistentStorage.SetSetting_String(SavedLanguageKey, "English");
    }

    private void OnEnable()
    {
        LocalizationManager.OnLocalizeEvent += RefreshButtonLabel;
    }

    private void OnDisable()
    {
        LocalizationManager.OnLocalizeEvent -= RefreshButtonLabel;
    }

    private void Start()
    {
        if (LocalizationManager.CurrentLanguage != englishLanguage)
        {
            LocalizationManager.SetLanguageAndCode(englishLanguage, englishCode, false, true);
        }

        RefreshButtonLabel();
        if (loadingSequence != null)
        {
            loadingSequence.RefreshForCurrentLanguage();
        }
    }

    public void ToggleLanguage()
    {
        bool chineseIsActive = LocalizationManager.CurrentLanguage == chineseLanguage;
        string nextLanguage = chineseIsActive ? englishLanguage : chineseLanguage;
        string nextCode = chineseIsActive ? englishCode : chineseCode;

        LocalizationManager.SetLanguageAndCode(nextLanguage, nextCode, false, true);

        RefreshButtonLabel();
        if (loadingSequence != null)
        {
            loadingSequence.RefreshForCurrentLanguage();
            loadingSequence.PreviewLocalizedTextAfterSwitch();
        }

        Debug.Log("LanguageToggle: current language = " + LocalizationManager.CurrentLanguage);
    }

    public void RefreshButtonLabel()
    {
        if (buttonLabel == null)
        {
            return;
        }

        buttonLabel.text = LocalizationManager.CurrentLanguage == chineseLanguage
            ? "中文"
            : "English";
    }
}
