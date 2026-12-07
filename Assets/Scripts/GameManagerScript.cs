using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    private enum State { Playing, Paused, Finished, Loading }

    [SerializeField] private Canvas canvas;
    [SerializeField] private Font interfaceFont;
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    private State state;
    private Camera playCamera;
    private ArcadeView view;
    private ArcadeRound round;
    private int displayedCombo;
    private int displayedSeconds;
    private bool displayedSlow;

    public static bool TimedMode { get; set; }
    public static int BestScore => Record(false);
    public static int BestChallenge => Record(true);
    public static bool ScoreBadge => PlayerPrefs.GetInt("BalloonShot.Badge.Score") == 1;
    public static bool ComboBadge => PlayerPrefs.GetInt("BalloonShot.Badge.Combo") == 1;
    public bool IsPlaying => state == State.Playing;
    public bool IsPaused => state == State.Paused;
    public float Difficulty => round.Difficulty;
    public float BalloonSpeed => round.SpeedScale;
    public bool IsTimed => round.Timed;

    private static string RecordKey(bool timed) => timed ? "BalloonShot.ChallengeScore" : "BalloonShot.BestScore";
    private static int Record(bool timed) => PlayerPrefs.GetInt(RecordKey(timed));

    private void Awake()
    {
        Time.timeScale = 1f;
        playCamera = Camera.main;
        round = new ArcadeRound(TimedMode);
        view = ArcadeView.Attach(canvas, interfaceFont);
        view.BuildGame(this);
        RefreshScore();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPlaying) PauseGame();
            else if (IsPaused) ResumeGame();
            return;
        }

        if (!IsPlaying) return;
        round.Tick(Time.deltaTime);
        if (round.Finished)
        {
            Finish();
            return;
        }
        if (displayedCombo != round.Combo || displayedSeconds != round.SecondsLeft || displayedSlow != round.IsSlow)
        {
            if (displayedCombo > 1 && round.Combo == 0) view.Notify("Đứt combo");
            RefreshScore();
        }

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
        int points = round.Pop(target.Kind);
        RefreshScore();
        view.Pop(playCamera.WorldToScreenPoint(target.transform.position), target.Tint, points);
        if (target.Kind == BalloonKind.Slow) view.Notify("Bóng bay chậm trong 3,5 giây");
        else if (target.Kind == BalloonKind.Gold) view.Notify("Bóng vàng +" + points);
        ArcadeSound.PlayPop(round.Combo);
    }

    private void RefreshScore()
    {
        displayedCombo = round.Combo;
        displayedSeconds = round.SecondsLeft;
        displayedSlow = round.IsSlow;
        view.SetScore(round.Score, round.Timed ? round.SecondsLeft : round.Lives, round.Combo);
    }

    public void BalloonEscaped()
    {
        if (!IsPlaying) return;
        bool brokeCombo = round.Combo > 1;
        round.Escape();
        RefreshScore();
        if (round.Finished)
        {
            Finish();
            return;
        }
        string message = round.Timed ? "Bóng đã thoát" : "Mất một mạng";
        view.Notify(brokeCombo ? message + " · Đứt combo" : message);
        ArcadeSound.Play(ArcadeSound.Cue.Escape);
    }

    private void Finish()
    {
        state = State.Finished;
        Time.timeScale = 0;
        int best = Record(round.Timed);
        bool record = round.Score > best;
        if (record)
        {
            best = round.Score;
            PlayerPrefs.SetInt(RecordKey(round.Timed), best);
        }

        bool newScoreBadge = round.Score >= 30 && !ScoreBadge;
        bool newComboBadge = round.BestCombo >= 10 && !ComboBadge;
        if (newScoreBadge) PlayerPrefs.SetInt("BalloonShot.Badge.Score", 1);
        if (newComboBadge) PlayerPrefs.SetInt("BalloonShot.Badge.Combo", 1);
        PlayerPrefs.Save();
        string badge = newScoreBadge && newComboBadge ? "Huy hiệu mới: 30 điểm và combo 10" :
            newScoreBadge ? "Huy hiệu mới: 30 điểm" : newComboBadge ? "Huy hiệu mới: combo 10" : "";
        view.ShowResult(round.Score, best, round.BestCombo, record, badge);
        ArcadeSound.Play(record ? ArcadeSound.Cue.Record : ArcadeSound.Cue.Result);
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
        if (!IsPaused) return;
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
