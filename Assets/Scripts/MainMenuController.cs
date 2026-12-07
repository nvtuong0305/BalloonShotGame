using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    private bool loading;

    private void Start()
    {
        Time.timeScale = 1f;
        ArcadeView.Attach(canvas).BuildMenu(BatDauGame);
    }

    public void BatDauGame()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }
}
