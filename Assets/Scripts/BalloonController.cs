using UnityEngine;

public class BalloonController : MonoBehaviour
{
    [SerializeField] private float upSpeed = 3f;
    [SerializeField] private GameObject explosionPrefab;

    private GameManagerScript round;
    private Camera playCamera;
    private SpriteRenderer sprite;
    private Collider2D hitbox;
    private float speed;
    private bool consumed;
    private float growth;
    private Vector3 fullScale;

    public BalloonKind Kind { get; private set; }

    public int Order => sprite.sortingOrder;
    public Color Tint => sprite.color;

    public void Launch(GameManagerScript manager, Camera camera, int order, BalloonKind kind)
    {
        round = manager;
        Kind = kind;
        playCamera = camera;
        speed = upSpeed * Mathf.Lerp(1f, 1.55f, manager.Difficulty);
        sprite = GetComponent<SpriteRenderer>();
        hitbox = GetComponent<Collider2D>();
        sprite.sortingOrder = order;
        sprite.color = kind == BalloonKind.Gold ? new Color32(255, 200, 55, 255) :
            kind == BalloonKind.Slow ? new Color32(77, 225, 244, 255) :
            Random.ColorHSV(0.56f, 0.97f, 0.58f, 0.84f, 0.9f, 1f);
        fullScale = transform.localScale;
        if (kind != BalloonKind.Normal) SpecialBalloonMark.Attach(transform, kind, order);
        if (!ArcadeView.ReducedEffects) transform.localScale = fullScale * 0.85f;
    }

    private void LateUpdate()
    {
        if (consumed || round == null || !round.IsPlaying) return;
        growth = Mathf.Min(1f, growth + Time.deltaTime * 5);
        transform.localScale = fullScale * (ArcadeView.ReducedEffects ? 1 : Mathf.Lerp(0.85f, 1f, growth));
        transform.position += Vector3.up * (speed * round.BalloonSpeed * Time.deltaTime);
        Rect safe = Screen.safeArea;
        float ceiling = safe.yMin + safe.height * 0.88f;
        if (playCamera.WorldToScreenPoint(sprite.bounds.min).y < ceiling) return;

        Consume();
        round.BalloonEscaped();
    }

    public bool TryPop()
    {
        if (consumed || !round.IsPlaying) return false;
        Consume();
        if (explosionPrefab != null && !ArcadeView.ReducedEffects) Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        return true;
    }

    private void Consume()
    {
        consumed = true;
        hitbox.enabled = false;
        sprite.enabled = false;
        Destroy(gameObject);
    }
}
