using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public class CardRingLayout : MonoBehaviour
{
    public const int CardCount = 9;
    public const int CenterIndex = 4;

    public RectTransform[] cards = new RectTransform[CardCount];

    [HideInInspector] public bool locked;

    private static readonly Vector2[] SlotAnchors =
    {
        new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(1f, 1f),
        new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1f, 0.5f),
        new Vector2(0f, 0f), new Vector2(0.5f, 0f), new Vector2(1f, 0f)
    };

    public RectTransform Container
    {
        get
        {
            if (cards == null || cards.Length != CardCount || cards[0] == null)
                return null;
            return cards[0].parent as RectTransform;
        }
    }

    public Vector2 GetLayoutSize()
    {
        RectTransform container = Container;
        return container != null ? container.rect.size : Vector2.zero;
    }

    public bool TryGetCenterAnchoredPosition(int index, out Vector2 position)
    {
        position = Vector2.zero;
        if (cards == null || index < 0 || index >= cards.Length || cards[index] == null)
            return false;

        RectTransform card = cards[index];
        RectTransform container = card.parent as RectTransform;
        if (container == null)
            return false;

        Rect containerRect = container.rect;
        Vector2 anchorPoint = new Vector2(
            Mathf.Lerp(containerRect.xMin, containerRect.xMax, card.anchorMin.x),
            Mathf.Lerp(containerRect.yMin, containerRect.yMax, card.anchorMin.y));

        position = containerRect.center - anchorPoint - card.rect.center;
        return true;
    }

    public Vector2 GetCenterAnchoredPosition(int index)
    {
        Vector2 position;
        return TryGetCenterAnchoredPosition(index, out position) ? position : Vector2.zero;
    }

    public bool ValidateConfiguration(out string error)
    {
        error = string.Empty;
        if (cards == null || cards.Length != CardCount)
        {
            error = "CardRingLayout requires exactly 9 cards.";
            return false;
        }

        RectTransform container = Container;
        if (container == null)
        {
            error = "CardRingLayout: every card needs an assigned RectTransform.";
            return false;
        }

        if ((container.anchorMin - Vector2.zero).sqrMagnitude > 1e-6f ||
            (container.anchorMax - Vector2.one).sqrMagnitude > 1e-6f)
        {
            error = "The Cards container must stretch to the whole Canvas (Anchor Min 0,0 / Anchor Max 1,1).";
            return false;
        }

        for (int i = 0; i < CardCount; i++)
        {
            RectTransform card = cards[i];
            if (card == null)
            {
                error = "CardRingLayout: card slot " + i + " is empty.";
                return false;
            }

            if (card.parent != container)
            {
                error = "All nine cards must be direct children of the same Cards container.";
                return false;
            }

            for (int j = 0; j < i; j++)
            {
                if (cards[j] == card)
                {
                    error = "CardRingLayout: a card is assigned to more than one slot.";
                    return false;
                }
            }

            Vector2 expected = SlotAnchors[i];
            if ((card.anchorMin - expected).sqrMagnitude > 1e-6f ||
                (card.anchorMax - expected).sqrMagnitude > 1e-6f ||
                (card.pivot - expected).sqrMagnitude > 1e-6f)
            {
                error = "Card slot " + i + " must have Anchor Min = Anchor Max = Pivot = " +
                        expected.x.ToString("0.###") + "," + expected.y.ToString("0.###") + ".";
                return false;
            }
        }

        return true;
    }

    public static Vector2 GetExpectedAnchor(int index)
    {
        if (index < 0 || index >= CardCount)
            return new Vector2(0.5f, 0.5f);
        return SlotAnchors[index];
    }
}