using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Font interfaceFont;
    private bool loading;

    private void Start()
    {
        Time.timeScale = 1f;
        ArcadeView.Attach(canvas, interfaceFont).BuildMenu(StartGame);
    }

    public void BatDauGame() => StartGame(false);

    private void StartGame(bool timed)
    {
        if (loading) return;
        loading = true;
        GameManagerScript.TimedMode = timed;
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }
}
