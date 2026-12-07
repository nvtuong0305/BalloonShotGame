using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed class ArcadeView : MonoBehaviour
{
    private static readonly Color Ink = new Color32(24, 34, 73, 255);
    private static readonly Color Cream = new Color32(255, 248, 224, 255);
    private static readonly Color Yellow = new Color32(255, 216, 90, 255);
    private static readonly Color Mint = new Color32(111, 241, 200, 255);
    private static readonly Color Pink = new Color32(255, 136, 163, 255);

    private CanvasScaler scaler;
    private RectTransform safe;
    private RectTransform effects;
    private Rect lastArea;
    private Vector2 lastScreen;
    private Sprite rounded;
    private Sprite ripple;
    private Font font;
    private Text score;
    private Text chances;
    private Text finalScore;
    private Text record;
    private Text combo;
    private Text notice;
    private Text resultCombo;
    private Text resultBadge;
    private Text resultTitle;
    private bool timed;
    private int activeBursts;
    private float noticeUntil;
    private const string EffectsKey = "BalloonShot.ReducedEffects";
    public static bool ReducedEffects { get; private set; }
    private GameObject paused;
    private GameObject pauseSettings;
    private GameObject result;

    public static ArcadeView Attach(Canvas canvas, Font interfaceFont)
    {
        InputSystemUIInputModule input = FindFirstObjectByType<InputSystemUIInputModule>();
        if (input != null && input.actionsAsset == null) input.AssignDefaultActions();
        foreach (Transform child in canvas.transform) child.gameObject.SetActive(false);

        RectTransform root = CreateRect("Arcade UI", canvas.transform);
        Stretch(root);
        ArcadeView view = root.gameObject.AddComponent<ArcadeView>();
        view.scaler = canvas.GetComponent<CanvasScaler>();
        view.scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        view.scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        view.font = interfaceFont != null ? interfaceFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ReducedEffects = PlayerPrefs.GetInt(EffectsKey) == 1;
        ArcadeSound.StartMusic();
        view.rounded = RoundedSprite();
        view.ripple = RippleSprite();
        view.effects = CreateRect("Effects", root);
        Stretch(view.effects);
        view.safe = CreateRect("Safe area", root);
        view.LateUpdate();
        if (!ReducedEffects) view.StartCoroutine(view.FadeIn());
        return view;
    }

    private IEnumerator FadeIn()
    {
        CanvasGroup group = gameObject.AddComponent<CanvasGroup>();
        const float duration = 0.18f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            group.alpha = elapsed / duration;
            yield return null;
        }
        group.alpha = 1;
    }

    public void BuildMenu(Action<bool> play)
    {
        RectTransform menu = CreateRect("Menu", safe);
        Stretch(menu);
        RectTransform card = Card(menu, 458);
        for (int i = 0; i < 3; i++)
        {
            RectTransform mark = Surface("Biểu tượng bóng", card, i == 1 ? Yellow : Pink);
            mark.GetComponent<Image>().type = Image.Type.Simple;
            Place(mark, (i - 1) * 27, 183, 19, 23);
            RectTransform knot = Surface("Đuôi bóng", mark, i == 1 ? Yellow : Pink);
            Place(knot, 0, -11, 6, 6);
            knot.localRotation = Quaternion.Euler(0, 0, 45);
        }
        Label(card, "BALLOON SHOT", 30, Cream, 0, 138, 280, 46);
        Label(card, $"Kỷ lục Arcade: {GameManagerScript.BestScore}  ·  60 giây: {GameManagerScript.BestChallenge}",
            16, Mint, 0, 92, 282, 34);
        MakeButton(card, "Chơi Arcade", Yellow, 0, 38, 256, () => play(false));
        MakeButton(card, "Thử thách 60 giây", Mint, 0, -20, 256, () => play(true));

        RectTransform settings = Overlay("Cài đặt");
        BuildSettings(settings, () => Switch(settings, menu));
        settings.gameObject.SetActive(false);
        MakeButton(card, "Cài đặt", Cream, 0, -136, 256, () => Switch(menu, settings));

        RectTransform guide = Overlay("Hướng dẫn");
        RectTransform guideCard = Card(guide, 410);
        Label(guideCard, "Hướng dẫn", 31, Cream, 0, 156, 270, 48);
        Label(guideCard,
            "Chạm hoặc bấm chuột vào bóng.\nArcade kết thúc khi mất 3 mạng.\nThử thách kết thúc sau 60 giây.\n\nNổ liên tiếp để nhận điểm combo.\nBóng vàng hình thoi: +3 điểm gốc.\nBóng xanh đồng hồ: làm chậm.",
            17, Cream, 0, 28, 276, 189);
        string scoreBadge = GameManagerScript.ScoreBadge ? "đã đạt" : "chưa đạt";
        string comboBadge = GameManagerScript.ComboBadge ? "đã đạt" : "chưa đạt";
        Label(guideCard, $"Huy hiệu 30 điểm: {scoreBadge}\nHuy hiệu combo 10: {comboBadge}",
            15, Mint, 0, -104, 272, 54);
        MakeButton(guideCard, "Quay lại", Yellow, 0, -163, 256, () => Switch(guide, menu));
        guide.gameObject.SetActive(false);
        MakeButton(card, "Hướng dẫn", Cream, 0, -78, 256, () => Switch(menu, guide));
    }

    private static void Switch(RectTransform from, RectTransform to)
    {
        from.gameObject.SetActive(false);
        to.gameObject.SetActive(true);
    }

    public void BuildGame(GameManagerScript game)
    {
        timed = game.IsTimed;
        RectTransform bar = Surface("Bảng điểm", safe, Ink);
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1);
        Place(bar, 0, -42, 328, 64);
        score = Label(bar, "", 21, Cream, -109, 11, 103, 31);
        combo = Label(bar, "", 15, Mint, -108, -14, 107, 25);
        chances = Label(bar, "", 17, Pink, -3, 0, 100, 42);
        MakeButton(bar, "Tạm dừng", Yellow, 109, 0, 100, game.PauseGame).fontSize = 15;
        notice = Label(safe, "", 15, Ink, 0, 0, 320, 29);
        notice.rectTransform.anchorMin = notice.rectTransform.anchorMax = new Vector2(0.5f, 1);
        notice.rectTransform.anchoredPosition = new Vector2(0, -91);
        Notify("Vàng: thêm điểm · Xanh đồng hồ: làm chậm", 4f);

        RectTransform panel = Overlay("Tạm dừng");
        paused = panel.gameObject;
        RectTransform card = Card(panel, 318);
        Label(card, "Tạm dừng", 34, Cream, 0, 108, 270, 56);
        MakeButton(card, "Tiếp tục", Yellow, 0, 38, 256, game.ResumeGame);
        RectTransform settings = Overlay("Cài đặt trong lượt");
        pauseSettings = settings.gameObject;
        BuildSettings(settings, () => Switch(settings, panel));
        settings.gameObject.SetActive(false);
        MakeButton(card, "Cài đặt", Mint, 0, -21, 256, () => Switch(panel, settings));
        MakeButton(card, "Về menu", Cream, 0, -80, 256, game.GoHome);
        paused.SetActive(false);

        panel = Overlay("Kết quả");
        result = panel.gameObject;
        card = Card(panel, 386);
        resultTitle = Label(card, "Kết thúc lượt", 32, Cream, 0, 145, 270, 54);
        finalScore = Label(card, "", 34, Yellow, 0, 89, 260, 48);
        record = Label(card, "", 18, Mint, 0, 47, 260, 30);
        resultCombo = Label(card, "", 18, Cream, 0, 19, 260, 28);
        resultBadge = Label(card, "", 15, Pink, 0, -12, 280, 30);
        MakeButton(card, "Chơi lại", Yellow, 0, -65, 256, game.RestartGame);
        MakeButton(card, "Về menu", Cream, 0, -123, 256, game.GoHome);
        result.SetActive(false);
    }

    public void SetScore(int points, int left, int chain)
    {
        score.text = $"Điểm {points}";
        chances.text = timed ? $"Còn {left}s" : $"Mạng {left}";
        combo.text = chain > 0 ? $"Combo {chain}" : "";
    }

    public void Notify(string message, float duration = 1.35f)
    {
        notice.text = message;
        noticeUntil = Time.unscaledTime + duration;
    }

    public void SetPaused(bool isPaused)
    {
        pauseSettings.SetActive(false);
        paused.SetActive(isPaused);
    }

    public void ShowResult(int points, int best, int bestCombo, bool newRecord, string badge)
    {
        finalScore.text = $"{points} điểm";
        record.text = $"Kỷ lục: {best}";
        resultCombo.text = $"Combo cao nhất: {bestCombo}";
        resultTitle.text = newRecord ? "Kỷ lục mới!" : "Kết thúc lượt";
        resultBadge.text = badge;
        result.SetActive(true);
        if (newRecord && !ReducedEffects) StartCoroutine(Confetti(resultTitle.rectTransform));
    }

    private IEnumerator Confetti(RectTransform anchor)
    {
        RectTransform[] pieces = new RectTransform[16];
        for (int i = 0; i < pieces.Length; i++)
        {
            pieces[i] = Surface("Pháo giấy", anchor, i % 3 == 0 ? Pink : i % 3 == 1 ? Mint : Yellow);
            Place(pieces[i], 0, 0, 8, 12);
            pieces[i].localRotation = Quaternion.Euler(0, 0, i * 29);
        }
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                Vector2 direction = new Vector2(Mathf.Cos(i * 2.4f), Mathf.Sin(i * 2.4f));
                pieces[i].anchoredPosition = direction * (25 + t * 90) + Vector2.down * (t * t * 75);
                pieces[i].localScale = Vector3.one * (1 - t);
            }
            yield return null;
        }
        foreach (RectTransform piece in pieces) Destroy(piece.gameObject);
    }

    public void Pop(Vector2 screenPoint, Color tint, int points)
    {
        if (activeBursts >= 8) return;
        activeBursts++;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(effects, screenPoint, null, out Vector2 point);
        RectTransform burst = CreateRect("Pop feedback", effects);
        Place(burst, point.x, point.y, 1, 1);
        CanvasGroup group = burst.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        RectTransform[] sparks = new RectTransform[ReducedEffects ? 2 : 8];
        for (int i = 0; i < sparks.Length; i++)
        {
            sparks[i] = Surface("Spark", burst, i % 2 == 0 ? tint : Yellow);
            Place(sparks[i], 0, 0, 13, 13);
        }
        Text caption = Label(burst, "+" + points, 28, Cream, 0, 16, 68, 40);
        caption.gameObject.AddComponent<Outline>().effectColor = Ink;
        RectTransform ring = null;
        if (!ReducedEffects)
        {
            ring = Surface("Vòng nổ", burst, tint);
            ring.GetComponent<Image>().sprite = ripple;
            ring.GetComponent<Image>().type = Image.Type.Simple;
            Place(ring, 0, 0, 24, 24);
            ring.SetAsFirstSibling();
        }
        StartCoroutine(AnimatePop(burst, sparks, caption.rectTransform, ring, group));
    }

    private IEnumerator AnimatePop(RectTransform burst, RectTransform[] sparks, RectTransform caption, RectTransform ring, CanvasGroup group)
    {
        const float duration = 0.45f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float t = elapsed / duration;
            float spread = 1 - (1 - t) * (1 - t);
            for (int i = 0; i < sparks.Length; i++)
            {
                float angle = i * 2 * Mathf.PI / sparks.Length;
                sparks[i].anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (8 + 48 * spread);
                sparks[i].localScale = Vector3.one * (1 - 0.7f * t);
            }
            caption.anchoredPosition = new Vector2(0, 16 + 48 * spread);
            if (ring != null) ring.localScale = Vector3.one * (1 + 3 * spread);
            group.alpha = 1 - t * t;
            yield return null;
        }
        activeBursts--;
        Destroy(burst.gameObject);
    }

    private void LateUpdate()
    {
        if (notice != null && Time.unscaledTime >= noticeUntil && notice.text.Length > 0) notice.text = "";
        Vector2 screen = new Vector2(Screen.width, Screen.height);
        Rect area = Screen.safeArea;
        if (screen == lastScreen && area == lastArea) return;
        if (screen.x <= 0 || screen.y <= 0) return;
        lastScreen = screen;
        lastArea = area;
        safe.anchorMin = new Vector2(area.xMin / screen.x, area.yMin / screen.y);
        safe.anchorMax = new Vector2(area.xMax / screen.x, area.yMax / screen.y);
        safe.offsetMin = safe.offsetMax = Vector2.zero;
        float fit = Mathf.Min(area.width / screen.x, area.height / screen.y);
        scaler.referenceResolution = new Vector2(360, 640) / Mathf.Max(0.01f, fit);
    }

    private void BuildSettings(RectTransform panel, Action close)
    {
        RectTransform card = Card(panel, 400);
        Label(card, "Cài đặt", 34, Cream, 0, 154, 270, 50);
        AddVolume(card, "Nhạc", 91, ArcadeSound.MusicVolume, ArcadeSound.SetMusicVolume);
        AddVolume(card, "Hiệu ứng âm", 34, ArcadeSound.SfxVolume, ArcadeSound.SetSfxVolume);
        MakeToggle(card, -29, () => ArcadeSound.Muted ? "Âm thanh: Tắt" : "Âm thanh: Bật",
            () => ArcadeSound.SetMuted(!ArcadeSound.Muted));
        MakeToggle(card, -87, () => ReducedEffects ? "Giảm hiệu ứng: Bật" : "Giảm hiệu ứng: Tắt", () =>
        {
            ReducedEffects = !ReducedEffects;
            PlayerPrefs.SetInt(EffectsKey, ReducedEffects ? 1 : 0);
            PlayerPrefs.Save();
        });
        MakeButton(card, "Quay lại", Yellow, 0, -145, 256, close);
    }

    private void MakeToggle(RectTransform parent, float y, Func<string> title, Action change)
    {
        Text label = null;
        label = MakeButton(parent, title(), Mint, 0, y, 256, () =>
        {
            change();
            label.text = title();
            ArcadeSound.Play(ArcadeSound.Cue.Click);
        }, false);
    }

    private void AddVolume(RectTransform parent, string name, float y, float value, Action<float> set)
    {
        int level = Mathf.RoundToInt(value * 5f);
        Text label = Label(parent, $"{name} {level * 20}%", 16, Cream, 0, y, 156, 44);
        void Adjust(int direction)
        {
            level = Mathf.Clamp(level + direction, 0, 5);
            label.text = $"{name} {level * 20}%";
            set(level / 5f);
        }
        MakeButton(parent, "−", Cream, -105, y, 47, () => Adjust(-1));
        MakeButton(parent, "+", Cream, 105, y, 47, () => Adjust(1));
    }

    private RectTransform Overlay(string title)
    {
        RectTransform rect = CreateRect(title, safe);
        Stretch(rect);
        rect.gameObject.AddComponent<Image>().color = new Color(0.065f, 0.09f, 0.2f, 0.83f);
        return rect;
    }

    private RectTransform Card(Transform parent, float height)
    {
        Place(Surface("Shadow", parent, new Color32(12, 24, 56, 170)), 0, -7, 320, height);
        RectTransform card = Surface("Card", parent, Ink);
        Place(card, 0, 0, 320, height);
        return card;
    }

    private Text MakeButton(Transform parent, string title, Color color, float x, float y, float width,
        Action action, bool clickSound = true)
    {
        RectTransform rect = Surface(title, parent, color);
        Place(rect, x, y, width, 49);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        button.targetGraphic.raycastTarget = true;
        button.onClick.AddListener(() =>
        {
            if (clickSound) ArcadeSound.Play(ArcadeSound.Cue.Click);
            action();
        });
        return Label(rect, title, 21, Ink, 0, 0, width - 10, 45);
    }

    private RectTransform Surface(string title, Transform parent, Color color)
    {
        RectTransform rect = CreateRect(title, parent);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = rounded;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    private Text Label(Transform parent, string title, int size, Color color, float x, float y, float w, float h)
    {
        RectTransform rect = CreateRect("Label", parent);
        Place(rect, x, y, w, h);
        Text label = rect.gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.raycastTarget = false;
        label.text = title;
        return label;
    }

    private static RectTransform CreateRect(string title, Transform parent)
    {
        RectTransform rect = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * 0.5f;
        return rect;
    }

    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static Sprite RoundedSprite()
    {
        const int size = 36;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 corner = new Vector2(Mathf.Max(0, Mathf.Abs(x - 17.5f) - 4),
                    Mathf.Max(0, Mathf.Abs(y - 17.5f) - 4));
                texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(14.5f - corner.magnitude)));
            }
        }
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f,
            100, 0, SpriteMeshType.FullRect, new Vector4(15, 15, 15, 15));
    }

    private static Sprite RippleSprite()
    {
        const int size = 48;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = new Vector2(x - 23.5f, y - 23.5f).magnitude;
                texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(1.7f - Mathf.Abs(distance - 20))));
            }
        }
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f);
    }

    private void OnDestroy()
    {
        if (rounded == null) return;
        Destroy(rounded.texture);
        Destroy(rounded);
        Destroy(ripple.texture);
        Destroy(ripple);
    }
}
