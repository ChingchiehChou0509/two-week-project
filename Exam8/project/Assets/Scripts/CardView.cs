using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public int index;
    public int[] blockerIndices = new int[0];
    public Button button;
    public Image image;
    public CanvasGroup canvasGroup;
    public Sprite clickableSprite;
    public Sprite blockedSprite;
}