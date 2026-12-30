using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class CardConvergeController : MonoBehaviour
{
    public Button playButton;
    public CardRingLayout ringLayout;
    public RectTransform[] cards = new RectTransform[9];
    [Min(0.05f)] public float moveDuration = 0.35f;
    [Min(0f)] public float gapBetweenCards = 0.02f;
    [Min(0f)] public float centerHold = 0.25f;

    private static readonly int[] ArrivalOrder = { 0, 1, 2, 3, 5, 6, 7, 8 };

    private Sequence sequence;
    private bool animating;
    private bool buttonWasInteractable;
    private Vector2 lastLayoutSize;
    private RectTransform[] originalOrder;
    private int[] originalSiblingIndices;
    private Vector2[] restPositions;
    private Vector2[] centerPositions;

    public bool IsAnimating
    {
        get { return animating; }
    }

    private void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);
    }

    private void OnDestroy()
    {
        if (playButton != null)
            playButton.onClick.RemoveListener(OnPlayClicked);
        if (animating || sequence != null)
            StopAndReset();
    }

    private void OnDisable()
    {
        if (animating || sequence != null)
            StopAndReset();
    }

    private void Update()
    {
        if (!animating)
            return;

        if (ringLayout == null)
        {
            Debug.LogError("CardRingLayout became unavailable during the animation.", this);
            StopAndReset();
            return;
        }

        Vector2 size = ringLayout.GetLayoutSize();
        if ((size - lastLayoutSize).sqrMagnitude > 0.01f)
            StopAndReset();
    }

    public void OnPlayClicked()
    {
        if (animating || !isActiveAndEnabled)
            return;

        if (!HasValidCards())
            return;

        originalOrder = (RectTransform[])cards.Clone();
        originalSiblingIndices = new int[cards.Length];
        for (int i = 0; i < cards.Length; i++)
            originalSiblingIndices[i] = cards[i].GetSiblingIndex();
        Array.Sort(originalSiblingIndices, originalOrder);

        restPositions = new Vector2[cards.Length];
        centerPositions = new Vector2[cards.Length];
        for (int i = 0; i < cards.Length; i++)
        {
            restPositions[i] = cards[i].anchoredPosition;
            centerPositions[i] = ringLayout.GetCenterAnchoredPosition(i);
        }

        lastLayoutSize = ringLayout.GetLayoutSize();
        animating = true;
        ringLayout.locked = true;

        if (playButton != null)
        {
            buttonWasInteractable = playButton.interactable;
            playButton.interactable = false;
        }

        cards[CardRingLayout.CenterIndex].SetAsLastSibling();

        BuildSequence();
    }

    private bool HasValidCards()
    {
        if (ringLayout == null || cards == null || cards.Length != CardRingLayout.CardCount ||
            ringLayout.cards == null || ringLayout.cards.Length != CardRingLayout.CardCount)
        {
            Debug.LogError("Assign a ring layout and exactly nine cards to both components.", this);
            return false;
        }

        string layoutError;
        if (!ringLayout.ValidateConfiguration(out layoutError))
        {
            Debug.LogError(layoutError, this);
            return false;
        }

        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] == null || cards[i] != ringLayout.cards[i])
            {
                Debug.LogError("Both components must reference the same nine cards in the same order.", this);
                return false;
            }
        }

        return true;
    }

    private void BuildSequence()
    {
        sequence = DOTween.Sequence();
        sequence.SetAutoKill(true);

        for (int n = 0; n < ArrivalOrder.Length; n++)
        {
            int index = ArrivalOrder[n];
            sequence.AppendCallback(() => BringBelowCenter(index));
            sequence.Append(cards[index].DOAnchorPos(centerPositions[index], moveDuration).SetEase(Ease.InOutQuad));
            if (gapBetweenCards > 0f)
                sequence.AppendInterval(gapBetweenCards);
        }

        if (centerHold > 0f)
            sequence.AppendInterval(centerHold);

        for (int n = ArrivalOrder.Length - 1; n >= 0; n--)
        {
            int index = ArrivalOrder[n];
            sequence.AppendCallback(() => BringBelowCenter(index));
            sequence.Append(cards[index].DOAnchorPos(restPositions[index], moveDuration).SetEase(Ease.InOutQuad));
            if (gapBetweenCards > 0f)
                sequence.AppendInterval(gapBetweenCards);
        }

        sequence.OnComplete(HandleSequenceComplete);
    }

    private void BringBelowCenter(int index)
    {
        cards[index].SetAsLastSibling();
        cards[CardRingLayout.CenterIndex].SetAsLastSibling();
    }

    private void HandleSequenceComplete()
    {
        sequence = null;
        ResetState();
    }

    private void StopAndReset()
    {
        if (sequence != null)
        {
            sequence.Kill(false);
            sequence = null;
        }

        ResetState();
    }

    private void ResetState()
    {
        if (restPositions != null)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                if (cards[i] != null)
                    cards[i].anchoredPosition = restPositions[i];
            }
        }

        if (originalOrder != null)
        {
            for (int i = 0; i < originalOrder.Length; i++)
            {
                if (originalOrder[i] != null)
                    originalOrder[i].SetSiblingIndex(originalSiblingIndices[i]);
            }
        }

        originalOrder = null;
        originalSiblingIndices = null;
        restPositions = null;
        centerPositions = null;

        if (ringLayout != null)
            ringLayout.locked = false;

        if (animating && playButton != null)
            playButton.interactable = buttonWasInteractable;

        animating = false;
    }
}