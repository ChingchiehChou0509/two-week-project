using System.Collections.Generic;
using DG.Tweening;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Project8GameController : MonoBehaviour
{
    [Header("Cards")]
    public CardView[] cards = new CardView[6];
    public RectTransform cardsRoot;

    [Header("Reward Spine")]
    public GameObject rewardRoot;
    public SkeletonGraphic rewardSpine;
    public BoneFollowerGraphic propFollower;
    public BoneFollowerGraphic numFollower;

    [Header("Effects and restart")]
    public GameObject clickEffectPrefab;
    public Transform clickEffectsRoot;
    public GameObject restartButton;

    [Header("Timing")]
    [Min(0.01f)] public float cardRemoveDuration = 0.18f;

    private bool[] removed;
    private bool rewardStarted;
    private readonly List<GameObject> effects = new List<GameObject>();

    private void Start()
    {
        removed = new bool[cards.Length];

        for (int i = 0; i < cards.Length; i++)
        {
            CardView card = cards[i];
            if (card == null)
            {
                Debug.LogError("Card slot " + i + " is not assigned.", this);
                continue;
            }

            card.index = i;
            if (card.canvasGroup == null)
                card.canvasGroup = card.GetComponent<CanvasGroup>();
            if (card.button == null)
                card.button = card.GetComponent<Button>();
            if (card.image == null)
                card.image = card.GetComponent<Image>();

            int capturedIndex = i;
            card.button.onClick.AddListener(() => OnCardClicked(capturedIndex));

            card.canvasGroup.alpha = 1f;
            card.transform.localScale = Vector3.one;
            card.gameObject.SetActive(true);
        }

        if (rewardRoot != null)
            rewardRoot.SetActive(false);
        if (restartButton != null)
        {
            restartButton.SetActive(false);
            Button restart = restartButton.GetComponent<Button>();
            if (restart != null)
                restart.onClick.AddListener(RestartGame);
        }

        RefreshAvailability();
    }

    private void OnDestroy()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] != null)
                DOTween.Kill(cards[i]);
        }

        if (rewardSpine != null && rewardSpine.AnimationState != null)
            rewardSpine.AnimationState.Complete -= OnSpineAnimationComplete;
    }

    private void RefreshAvailability()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            CardView card = cards[i];
            if (card == null)
                continue;

            bool clickable = !removed[i] && IsUnblocked(card);
            card.button.interactable = clickable;
            if (card.image != null)
            {
                Sprite target = clickable ? card.clickableSprite : card.blockedSprite;
                if (target != null)
                    card.image.sprite = target;
            }
        }
    }

    private bool IsUnblocked(CardView card)
    {
        if (card.blockerIndices == null)
            return true;

        for (int i = 0; i < card.blockerIndices.Length; i++)
        {
            int blocker = card.blockerIndices[i];
            if (blocker < 0 || blocker >= removed.Length || !removed[blocker])
                return false;
        }

        return true;
    }

    private void OnCardClicked(int index)
    {
        if (rewardStarted || removed[index])
            return;

        CardView card = cards[index];
        if (card == null || !IsUnblocked(card))
            return;

        removed[index] = true;
        card.button.interactable = false;
        RemoveCard(card);
    }

    private void RemoveCard(CardView card)
    {
        Vector3 startScale = card.transform.localScale;
        float duration = Mathf.Max(0.01f, cardRemoveDuration);

        Sequence sequence = DOTween.Sequence().SetTarget(card);
        sequence.Join(
            card.transform.DOScale(startScale * 0.72f, duration)
                .SetEase(Ease.InOutQuad));
        sequence.Join(
            DOTween.To(
                    () => card.canvasGroup.alpha,
                    value => card.canvasGroup.alpha = value,
                    0f,
                    duration)
                .SetEase(Ease.InOutQuad));
        sequence.OnComplete(() =>
        {
            card.gameObject.SetActive(false);
            RefreshAvailability();

            if (AllCardsRemoved())
                BeginRewardSequence();
        });
    }

    private bool AllCardsRemoved()
    {
        for (int i = 0; i < removed.Length; i++)
        {
            if (!removed[i])
                return false;
        }
        return true;
    }

    private void BeginRewardSequence()
    {
        if (rewardStarted)
            return;
        rewardStarted = true;

        if (cardsRoot != null)
            cardsRoot.gameObject.SetActive(false);

        if (rewardRoot != null)
            rewardRoot.SetActive(true);

        if (rewardSpine == null)
        {
            Debug.LogError("Reward SkeletonGraphic is not assigned.", this);
            return;
        }

        rewardSpine.Initialize(false);
        if (propFollower != null)
            propFollower.Initialize();
        if (numFollower != null)
            numFollower.Initialize();

        rewardSpine.AnimationState.Complete -= OnSpineAnimationComplete;
        rewardSpine.AnimationState.Complete += OnSpineAnimationComplete;
        rewardSpine.AnimationState.SetAnimation(0, "open", false);
        rewardSpine.timeScale = 1f;
    }

    private void OnSpineAnimationComplete(TrackEntry entry)
    {
        if (entry == null || entry.Animation == null || entry.Animation.Name != "open")
            return;

        rewardSpine.AnimationState.Complete -= OnSpineAnimationComplete;
        rewardSpine.AnimationState.SetAnimation(0, "loop", true);

        SpawnClickEffects();

        if (restartButton != null)
            restartButton.SetActive(true);
    }

    private void SpawnClickEffects()
    {
        if (clickEffectPrefab == null)
            return;

        Transform parent = clickEffectsRoot != null ? clickEffectsRoot : rewardRoot.transform;
        Vector2[] offsets =
        {
            new Vector2(-270f, 80f),
            new Vector2(260f, 70f),
            new Vector2(-180f, -150f),
            new Vector2(190f, -155f)
        };

        for (int i = 0; i < offsets.Length; i++)
        {
            GameObject fx = Instantiate(clickEffectPrefab, parent);
            fx.name = "ClickEffect_" + i;
            fx.transform.localPosition = new Vector3(offsets[i].x, offsets[i].y, -0.2f);
            fx.transform.localScale = Vector3.one * 0.14f;

            ParticleSystem[] systems = fx.GetComponentsInChildren<ParticleSystem>(true);
            for (int j = 0; j < systems.Length; j++)
            {
                systems[j].Clear(true);
                systems[j].Play(true);
            }

            effects.Add(fx);
        }
    }

    private void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0)
            SceneManager.LoadScene(scene.buildIndex);
        else
            SceneManager.LoadScene(scene.name);
    }
}