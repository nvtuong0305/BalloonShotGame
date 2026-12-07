using System.Collections;
using UnityEngine;

public class BalloonSpawner : MonoBehaviour
{
    [SerializeField] private BalloonController balloonPrefab;
    [SerializeField] private float spawnTime = 1.1f;

    private IEnumerator Start()
    {
        GameManagerScript round = GetComponentInParent<GameManagerScript>();
        Camera playCamera = Camera.main;
        SpriteRenderer sprite = balloonPrefab.GetComponent<SpriteRenderer>();
        Vector3 halfSize = Vector3.Scale(sprite.sprite.bounds.extents, sprite.transform.localScale);
        int order = 0;
        yield return new WaitForSeconds(0.45f);
        while (true)
        {
            while (round.IsPaused) yield return null;
            if (!round.IsPlaying) yield break;
            Rect safe = Screen.safeArea;
            Vector3 bottom = playCamera.ScreenToWorldPoint(safe.min);
            Vector3 top = playCamera.ScreenToWorldPoint(safe.max);
            float center = (bottom.x + top.x) * 0.5f;
            float span = Mathf.Max(0f, (top.x - bottom.x) * 0.5f - halfSize.x);
            Vector3 position = new Vector3(center + Random.Range(-span, span), bottom.y - halfSize.y, 0f);
            BalloonController balloon = Instantiate(balloonPrefab, position, Quaternion.identity);
            float special = order < 3 ? 1f : Random.value;
            BalloonKind kind = special < 0.08f ? BalloonKind.Gold :
                special < 0.14f ? BalloonKind.Slow : BalloonKind.Normal;
            balloon.Launch(round, playCamera, 5 + 2 * (order++ % 15000), kind);
            yield return new WaitForSeconds(spawnTime * Mathf.Lerp(1f, 0.48f, round.Difficulty));
        }
    }
}
