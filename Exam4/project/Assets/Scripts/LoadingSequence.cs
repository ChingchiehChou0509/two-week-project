using System.Collections;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSequence : MonoBehaviour
{
    [Header("UI References")]
    public Slider progressSlider;
    public CanvasGroup sliderGroup;
    public Text loadingText;
    public CanvasGroup textGroup;

    [Header("Timing (seconds)")]
    [Min(0f)] public float fillDuration = 5f;
    [Min(0f)] public float sliderFadeDuration = 5f;
    [Min(0f)] public float textFadeDuration = 5f;
    [Min(0.01f)] public float dotInterval = 0.35f;

    [Header("Localization")]
    public string loadingTerm = "Loading";

    private int currentDotCount;
    private bool sequenceComplete;

    private void OnEnable()
    {
        LocalizationManager.OnLocalizeEvent += RefreshForCurrentLanguage;
    }

    private void OnDisable()
    {
        LocalizationManager.OnLocalizeEvent -= RefreshForCurrentLanguage;
    }

    private void Start()
    {
        StartCoroutine(RunSequence());
    }

    private IEnumerator RunSequence()
    {
        if (progressSlider == null || sliderGroup == null ||
            loadingText == null || textGroup == null)
        {
            Debug.LogError("LoadingSequence: one or more UI references are missing.", this);
            yield break;
        }

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 100f;
        sequenceComplete = false;
        progressSlider.value = 0f;
        sliderGroup.alpha = 1f;
        textGroup.alpha = 1f;
        currentDotCount = 0;
        ApplyLoadingText(0);

        Coroutine dotLoop = StartCoroutine(AnimateDots());

        yield return FillSlider(fillDuration);
        Debug.Log("LoadingSequence: slider fill complete");

        yield return Fade(sliderGroup, 1f, 0f, sliderFadeDuration);
        Debug.Log("LoadingSequence: slider fade complete");

        yield return Fade(textGroup, 1f, 0f, textFadeDuration);
        Debug.Log("LoadingSequence: text fade complete");

        StopCoroutine(dotLoop);
        sequenceComplete = true;
        currentDotCount = 0;
        ApplyLoadingText(0);
    }

    private IEnumerator FillSlider(float seconds)
    {
        if (seconds <= 0f)
        {
            progressSlider.value = 100f;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < seconds)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / seconds);
            progressSlider.value = Mathf.Lerp(0f, 100f, progress);
            yield return null;
        }

        progressSlider.value = 100f;
    }

    private static IEnumerator Fade(CanvasGroup group, float from, float to, float seconds)
    {
        if (seconds <= 0f)
        {
            group.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        group.alpha = from;
        while (elapsed < seconds)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / seconds);
            group.alpha = Mathf.Lerp(from, to, progress);
            yield return null;
        }

        group.alpha = to;
    }

    private IEnumerator AnimateDots()
    {
        int dotCount = 0;
        while (true)
        {
            ApplyLoadingText(dotCount);
            dotCount = (dotCount + 1) % 4;
            yield return new WaitForSeconds(dotInterval);
        }
    }

    public void RefreshForCurrentLanguage()
    {
        if (loadingText != null)
        {
            ApplyLoadingText(currentDotCount);
        }
    }

    public void PreviewLocalizedTextAfterSwitch()
    {
        if (sequenceComplete)
        {
            sequenceComplete = false;
            textGroup.alpha = 1f;
            StartCoroutine(PreviewTextFade());
        }
    }

    private IEnumerator PreviewTextFade()
    {
        Coroutine dotLoop = StartCoroutine(AnimateDots());
        yield return Fade(textGroup, 1f, 0f, textFadeDuration);
        StopCoroutine(dotLoop);
        sequenceComplete = true;
        currentDotCount = 0;
        ApplyLoadingText(0);
    }

    private void ApplyLoadingText(int dotCount)
    {
        currentDotCount = dotCount;
        string localizedWord = LocalizationManager.GetTranslation(loadingTerm);
        if (string.IsNullOrEmpty(localizedWord))
        {
            localizedWord = "Loading";
        }

        loadingText.text = localizedWord + new string('.', dotCount);
    }
}
