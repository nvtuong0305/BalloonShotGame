using UnityEngine;

public sealed class SpecialBalloonMark : MonoBehaviour
{
    private SpriteRenderer mark;
    private Sprite icon;
    private SpriteRenderer glint;
    private float elapsed;
    private const int Size = 32;

    public static void Attach(Transform parent, BalloonKind kind, int order)
    {
        GameObject child = new GameObject("Special balloon symbol");
        child.transform.SetParent(parent, false);
        child.transform.localPosition = new Vector3(0, 0.13f, 0);
        SpecialBalloonMark symbol = child.AddComponent<SpecialBalloonMark>();
        symbol.mark = child.AddComponent<SpriteRenderer>();
        symbol.icon = MakeIcon(kind);
        symbol.mark.sprite = symbol.icon;
        symbol.mark.sortingOrder = order + 1;
        GameObject sparkle = new GameObject("Sparkle");
        sparkle.transform.SetParent(child.transform, false);
        sparkle.transform.localScale = Vector3.one * 0.26f;
        symbol.glint = sparkle.AddComponent<SpriteRenderer>();
        symbol.glint.sprite = symbol.icon;
        symbol.glint.sortingOrder = order + 1;
        symbol.glint.enabled = !ArcadeView.ReducedEffects;
    }

    private void Update()
    {
        if (ArcadeView.ReducedEffects)
        {
            transform.localScale = Vector3.one;
            glint.enabled = false;
            return;
        }
        if (Time.deltaTime <= 0) return;
        elapsed += Time.deltaTime;
        glint.enabled = true;
        float phase = elapsed * 5f;
        glint.transform.localPosition = new Vector3(Mathf.Cos(phase) * 0.34f, Mathf.Sin(phase) * 0.34f);
        glint.color = new Color(1, 1, 1, 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(phase)));
        transform.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(elapsed * 6));
    }

    private static Sprite MakeIcon(BalloonKind kind)
    {
        Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        Color dark = new Color32(24, 34, 73, 255);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                Vector2 p = new Vector2(x - 15.5f, y - 15.5f);
                bool ink = kind == BalloonKind.Gold
                    ? Mathf.Abs(p.x) + Mathf.Abs(p.y) <= 10f
                    : Mathf.Abs(p.magnitude - 8f) < 1.7f ||
                      (Mathf.Abs(p.x) < 1.5f && p.y >= -1 && p.y <= 5) ||
                      (Mathf.Abs(p.y) < 1.5f && p.x >= 0 && p.x <= 5);
                texture.SetPixel(x, y, ink ? dark : Color.clear);
            }
        }
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0, 0, Size, Size), Vector2.one * 0.5f, 85);
    }

    private void OnDestroy()
    {
        Destroy(icon.texture);
        Destroy(icon);
    }
}
