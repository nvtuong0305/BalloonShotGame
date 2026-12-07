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

    public int Order => sprite.sortingOrder;
    public Color Tint => sprite.color;

    public void Launch(GameManagerScript manager, Camera camera, int order)
    {
        round = manager;
        playCamera = camera;
        speed = upSpeed * Mathf.Lerp(1f, 1.55f, manager.Difficulty);
        sprite = GetComponent<SpriteRenderer>();
        hitbox = GetComponent<Collider2D>();
        sprite.sortingOrder = order;
        sprite.color = Random.ColorHSV(0f, 1f, 0.62f, 0.86f, 0.94f, 1f);
    }

    private void LateUpdate()
    {
        if (consumed || round == null || !round.IsPlaying) return;
        transform.position += Vector3.up * (speed * Time.deltaTime);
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
        if (explosionPrefab != null) Instantiate(explosionPrefab, transform.position, Quaternion.identity);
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
