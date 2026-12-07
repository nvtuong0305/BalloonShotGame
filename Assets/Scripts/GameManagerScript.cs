using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    private enum State { Playing, Paused, Finished, Loading }
    private const string RecordKey = "BalloonShot.BestScore";
    [SerializeField] private Canvas canvas;
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    private State state;
    private Camera playCamera;
    private ArcadeView view;
    private int score;
    private int remaining = 3;

    public bool IsPlaying => state == State.Playing;
    public bool IsPaused => state == State.Paused;
    public float Difficulty => Mathf.Clamp01(score / 40f);
    public static int BestScore => PlayerPrefs.GetInt(RecordKey);

    private void Awake()
    {
        Time.timeScale = 1f;
        playCamera = Camera.main;
        view = ArcadeView.Attach(canvas);
        view.BuildGame(this);
        RefreshScore();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPlaying) PauseGame();
            else if (state == State.Paused) ResumeGame();
            return;
        }

        if (!IsPlaying) return;
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began) Shoot(touch.position, touch.fingerId);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            Shoot(Input.mousePosition, -1);
        }
    }

    private void Shoot(Vector2 position, int pointerId)
    {
        if (!IsPlaying) return;
        EventSystem events = EventSystem.current;
        if (events != null)
        {
            uiHits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = position, pointerId = pointerId }, uiHits);
            if (uiHits.Count > 0) return;
        }

        Physics2D.SyncTransforms();
        Vector2 point = playCamera.ScreenToWorldPoint(position);
        BalloonController target = null;
        foreach (Collider2D hit in Physics2D.OverlapPointAll(point))
        {
            if (!hit.TryGetComponent(out BalloonController balloon)) continue;
            if (target == null || balloon.Order > target.Order) target = balloon;
        }

        if (target == null || !target.TryPop()) return;
        score++;
        RefreshScore();
        view.Pop(playCamera.WorldToScreenPoint(target.transform.position), target.Tint);
        ArcadeSound.Play(ArcadeSound.Cue.Pop);
    }

    private void RefreshScore() => view.SetScore(score, remaining);

    public void BalloonEscaped()
    {
        if (!IsPlaying) return;
        remaining--;
        RefreshScore();
        if (remaining > 0)
        {
            ArcadeSound.Play(ArcadeSound.Cue.Escape);
            return;
        }

        state = State.Finished;
        Time.timeScale = 0;
        if (score > BestScore)
        {
            PlayerPrefs.SetInt(RecordKey, score);
            PlayerPrefs.Save();
        }
        view.ShowResult(score, BestScore);
        ArcadeSound.Play(ArcadeSound.Cue.Result);
    }

    public void PauseGame()
    {
        if (!IsPlaying) return;
        state = State.Paused;
        Time.timeScale = 0;
        view.SetPaused(true);
    }

    public void ResumeGame()
    {
        if (state != State.Paused) return;
        state = State.Playing;
        view.SetPaused(false);
        Time.timeScale = 1f;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && IsPlaying) PauseGame();
    }

    public void RestartGame() => Load("Game");
    public void GoHome() => Load("Menu");

    private void Load(string scene)
    {
        if (state == State.Loading) return;
        state = State.Loading;
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene, LoadSceneMode.Single);
    }
}
