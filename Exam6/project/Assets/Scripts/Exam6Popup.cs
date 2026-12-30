using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public sealed class Exam6Popup : MonoBehaviour
{
    [Serializable]
    public sealed class Entry
    {
        public int index;
        public string image;
        public string color;
    }

    [Serializable]
    public sealed class Configuration
    {
        public Entry[] items;
    }

    // Arts/nums 下的 13 张图按编号依次是 A、2～10、J、Q、K。
    private static readonly string[] Ranks =
    {
        "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"
    };

    [SerializeField] private Text status;
    private AssetBundle configs;
    private AssetBundle images;
    private AssetBundle prefabs;
    private Entry[] entries;
    private readonly Dictionary<int, Sprite> spritesByIndex = new Dictionary<int, Sprite>();
    private GameObject template;
    private GameObject panel;
    private Sprite glyph;
    private Tween animationTween;
    private bool busy;

    public void Open()
    {
        if (!busy && panel == null)
        {
            StartCoroutine(OpenPanel());
        }
    }

    private IEnumerator OpenPanel()
    {
        busy = true;
        if (entries == null)
        {
            status.text = "Loading assets…";
            if (configs == null)
                yield return ReadBundle("configs", bundle => configs = bundle);
            if (images == null)
                yield return ReadBundle("images", bundle => images = bundle);
            if (prefabs == null)
                yield return ReadBundle("prefabs", bundle => prefabs = bundle);

            if (configs == null || images == null || prefabs == null)
            {
                Fail("AssetBundle load failed");
                yield break;
            }

            TextAsset json = configs.LoadAsset<TextAsset>("Assets/Configs/nums.json");
            template = prefabs.LoadAsset<GameObject>("Assets/Prefabs/Panel.prefab");
            spritesByIndex.Clear();
            foreach (Sprite loadedSprite in images.LoadAllAssets<Sprite>())
            {
                RegisterSprite(loadedSprite);
            }
            entries = ParseEntries(json);

            if (entries == null || entries.Length == 0 ||
                spritesByIndex.Count != Ranks.Length || template == null)
            {
                entries = null;
                Fail("Invalid popup assets");
                yield break;
            }
        }

        Entry entry = entries[Random.Range(0, entries.Length)];
        if (entry == null || entry.index < 1 || entry.index > Ranks.Length ||
            entry.image != Ranks[entry.index - 1] ||
            !ColorUtility.TryParseHtmlString(entry.color, out Color tint) ||
            !spritesByIndex.TryGetValue(entry.index, out Sprite sprite))
        {
            Fail("Invalid glyph configuration");
            yield break;
        }
        glyph = sprite;

        status.text = "";
        panel = Instantiate(template, transform, false);
        RectTransform card = (RectTransform)panel.transform.Find("Card");
        CanvasGroup opacity = card.GetComponent<CanvasGroup>();
        Image image = card.Find("Glyph").GetComponent<Image>();
        image.sprite = glyph;
        image.color = tint;
        card.Find("Close").GetComponent<Button>().onClick.AddListener(Close);

        int animation = Random.Range(0, 3);
        Debug.Log($"Exam6 popup: {entry.index} / {entry.image} / {entry.color} / animation {animation + 1}");
        Vector2 end = card.anchoredPosition;
        const float duration = 0.35f;
        switch (animation)
        {
            case 0: // 缩放弹出
                card.localScale = Vector3.one * 0.55f;
                animationTween = card.DOScale(Vector3.one, duration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .OnComplete(FinishAnimation);
                break;
            case 1: // 从底部滑入
                card.anchoredPosition = end + Vector2.down * 1400f;
                animationTween = card.DOAnchorPos(end, duration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .OnComplete(FinishAnimation);
                break;
            default: // 渐显
                opacity.alpha = 0f;
                animationTween = opacity.DOFade(1f, duration)
                    .SetEase(Ease.Linear)
                    .SetUpdate(true)
                    .OnComplete(FinishAnimation);
                break;
        }
    }

    private void RegisterSprite(Sprite loadedSprite)
    {
        const string prefix = "3_0_1_num_1_";
        if (loadedSprite != null && loadedSprite.name.StartsWith(prefix, StringComparison.Ordinal) &&
            int.TryParse(loadedSprite.name.Substring(prefix.Length), out int index) &&
            index >= 1 && index <= Ranks.Length)
        {
            spritesByIndex[index] = loadedSprite;
        }
    }

    private Entry[] ParseEntries(TextAsset json)
    {
        try
        {
            return json == null ? null : JsonUtility.FromJson<Configuration>(json.text)?.items;
        }
        catch (ArgumentException error)
        {
            Debug.LogException(error, this);
            return null;
        }
    }

    private void FinishAnimation()
    {
        animationTween = null;
        busy = false;
    }

    private static IEnumerator ReadBundle(string name, Action<AssetBundle> receive)
    {
        // 工程只生成 Android 的 AssetBundle；Editor 也读取这一套。
        string path = Path.Combine(Application.streamingAssetsPath, "Exam6", "Android", name);
        string url = path.Contains("://") ? path : new Uri(path).AbsoluteUri;
        using (UnityWebRequest request = UnityWebRequestAssetBundle.GetAssetBundle(url))
        {
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
                receive(DownloadHandlerAssetBundle.GetContent(request));
            else
                Debug.LogError($"Could not load Exam6 bundle {name}: {request.error}");
        }
    }

    private void Fail(string message)
    {
        status.text = message;
        Debug.LogError(message, this);
        busy = false;
    }

    private void Close()
    {
        if (animationTween != null)
        {
            animationTween.Kill(false);
            animationTween = null;
        }
        Destroy(panel);
        panel = null;
        glyph = null; // Sprite 由 images AssetBundle 持有，卸载 bundle 时一起释放
        busy = false;
    }

    private void OnDestroy()
    {
        Close();
        if (prefabs != null) prefabs.Unload(true);
        if (images != null) images.Unload(true);
        if (configs != null) configs.Unload(true);
    }
}
