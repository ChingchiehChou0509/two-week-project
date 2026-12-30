using DG.Tweening;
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

    private const string LoadingWord = "Loading";

    private Sequence loadingSequence;
    private Sequence dotsSequence;

    private void Start()
    {
        Play();
    }

    private void OnDisable()
    {
        Stop();
    }

    public void Play()
    {
        if (progressSlider == null || sliderGroup == null ||
            loadingText == null || textGroup == null)
        {
            Debug.LogError("LoadingSequence: one or more UI references are missing.", this);
            return;
        }

        Stop();

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 100f;
        progressSlider.value = 0f;
        sliderGroup.alpha = 1f;
        textGroup.alpha = 1f;
        loadingText.text = LoadingWord;

        dotsSequence = DOTween.Sequence();
        for (int i = 0; i < 4; i++)
        {
            int dotCount = i;
            dotsSequence.AppendCallback(() => SetLoadingText(dotCount));
            dotsSequence.AppendInterval(dotInterval);
        }

        dotsSequence.SetLoops(-1, LoopType.Restart);

        loadingSequence = DOTween.Sequence();
        loadingSequence.Append(progressSlider.DOValue(100f, fillDuration).SetEase(Ease.Linear));
        loadingSequence.Append(sliderGroup.DOFade(0f, sliderFadeDuration).SetEase(Ease.Linear));
        loadingSequence.Append(textGroup.DOFade(0f, textFadeDuration).SetEase(Ease.Linear));
        loadingSequence.OnComplete(Finish);
    }

    private void SetLoadingText(int dotCount)
    {
        loadingText.text = LoadingWord + new string('.', dotCount);
    }

    private void Finish()
    {
        if (dotsSequence != null)
        {
            dotsSequence.Kill();
            dotsSequence = null;
        }

        loadingSequence = null;
        progressSlider.value = 100f;
        sliderGroup.alpha = 0f;
        textGroup.alpha = 0f;
        loadingText.text = LoadingWord;
    }

    private void Stop()
    {
        if (dotsSequence != null)
        {
            dotsSequence.Kill();
            dotsSequence = null;
        }

        if (loadingSequence != null)
        {
            loadingSequence.Kill();
            loadingSequence = null;
        }
    }
}
