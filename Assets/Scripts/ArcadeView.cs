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
    private Font font;
    private Text score;
    private Text chances;
    private Text finalScore;
    private Text record;
    private GameObject paused;
    private GameObject result;

    public static ArcadeView Attach(Canvas canvas)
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
        view.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        view.rounded = RoundedSprite();
        view.effects = CreateRect("Effects", root);
        Stretch(view.effects);
        view.safe = CreateRect("Safe area", root);
        view.LateUpdate();
        return view;
    }

    public void BuildMenu(Action play)
    {
        RectTransform menu = CreateRect("Menu", safe);
        Stretch(menu);
        RectTransform card = Card(menu, 400);
        for (int i = 0; i < 3; i++)
        {
            RectTransform mark = Surface("Balloon emblem", card, i == 1 ? Yellow : Pink);
            mark.GetComponent<Image>().type = Image.Type.Simple;
            Place(mark, (i - 1) * 27, 154, 19, 23);
            RectTransform knot = Surface("Knot", mark, i == 1 ? Yellow : Pink);
            Place(knot, 0, -11, 6, 6);
            knot.localRotation = Quaternion.Euler(0, 0, 45);
        }
        Label(card, "BALLOON\nSHOT", 49, Cream, 0, 79, 272, 120);
        Label(card, "Tap to pop. Three escapes end the run.", 15, Cream, 0, -1, 274, 39);
        Label(card, $"BEST  {GameManagerScript.BestScore}", 19, Mint, 0, -46, 260, 36);
        MakeButton(card, "Play", Yellow, 0, -105, 256, play);

        RectTransform settings = Overlay("Settings");
        RectTransform settingsCard = Card(settings, 248);
        Label(settingsCard, "Settings", 35, Cream, 0, 69, 260, 50);
        AddSoundButton(settingsCard, 0);
        MakeButton(settingsCard, "Back", Mint, 0, -59, 256, () =>
        {
            settings.gameObject.SetActive(false);
            menu.gameObject.SetActive(true);
        });
        settings.gameObject.SetActive(false);
        MakeButton(card, "Settings", Mint, 0, -162, 256, () =>
        {
            settings.gameObject.SetActive(true);
            menu.gameObject.SetActive(false);
        });
    }

    public void BuildGame(GameManagerScript game)
    {
        RectTransform bar = Surface("Scoreboard", safe, Ink);
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1);
        Place(bar, 0, -38, 328, 56);
        score = Label(bar, "", 22, Cream, -100, 0, 116, 44);
        chances = Label(bar, "", 18, Pink, 12, 0, 98, 44);
        MakeButton(bar, "Pause", Yellow, 121, 0, 72, game.PauseGame).fontSize = 16;

        RectTransform panel = Overlay("Paused");
        paused = panel.gameObject;
        RectTransform card = Card(panel, 318);
        Label(card, "Paused", 38, Cream, 0, 108, 270, 56);
        MakeButton(card, "Resume", Yellow, 0, 38, 256, game.ResumeGame);
        AddSoundButton(card, -21);
        MakeButton(card, "Main menu", Cream, 0, -80, 256, game.GoHome);
        paused.SetActive(false);

        panel = Overlay("Result");
        result = panel.gameObject;
        card = Card(panel, 326);
        Label(card, "Round over", 36, Cream, 0, 112, 270, 55);
        finalScore = Label(card, "", 37, Yellow, 0, 54, 260, 53);
        record = Label(card, "", 18, Mint, 0, 12, 260, 33);
        MakeButton(card, "Play again", Yellow, 0, -45, 256, game.RestartGame);
        MakeButton(card, "Main menu", Cream, 0, -106, 256, game.GoHome);
        result.SetActive(false);
    }

    public void SetScore(int points, int left)
    {
        score.text = $"POP  {points}";
        chances.text = $"LEFT  {left}";
    }

    public void SetPaused(bool isPaused) => paused.SetActive(isPaused);

    public void ShowResult(int points, int best)
    {
        finalScore.text = points.ToString();
        record.text = $"BEST  {best}";
        result.SetActive(true);
    }

    public void Pop(Vector2 screenPoint, Color tint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(effects, screenPoint, null, out Vector2 point);
        RectTransform burst = CreateRect("Pop feedback", effects);
        Place(burst, point.x, point.y, 1, 1);
        CanvasGroup group = burst.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        RectTransform[] sparks = new RectTransform[8];
        for (int i = 0; i < sparks.Length; i++)
        {
            sparks[i] = Surface("Spark", burst, i % 2 == 0 ? tint : Yellow);
            Place(sparks[i], 0, 0, 13, 13);
        }
        Text caption = Label(burst, "+1", 28, Cream, 0, 16, 68, 40);
        caption.gameObject.AddComponent<Outline>().effectColor = Ink;
        StartCoroutine(AnimatePop(burst, sparks, caption.rectTransform, group));
    }

    private static IEnumerator AnimatePop(RectTransform burst, RectTransform[] sparks, RectTransform caption, CanvasGroup group)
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
            group.alpha = 1 - t * t;
            yield return null;
        }
        Destroy(burst.gameObject);
    }

    private void LateUpdate()
    {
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

    private void AddSoundButton(Transform parent, float y)
    {
        Text label = null;
        label = MakeButton(parent, SoundTitle(), Mint, 0, y, 256, () =>
        {
            ArcadeSound.SetMuted(!ArcadeSound.Muted);
            label.text = SoundTitle();
            ArcadeSound.Play(ArcadeSound.Cue.Click);
        }, false);
    }

    private static string SoundTitle() => ArcadeSound.Muted ? "Sound: off" : "Sound: on";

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

    private void OnDestroy()
    {
        if (rounded == null) return;
        Destroy(rounded.texture);
        Destroy(rounded);
    }
}
