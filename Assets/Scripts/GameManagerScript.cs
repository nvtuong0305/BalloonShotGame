using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện để load màn chơi

public class GameManagerScript : MonoBehaviour
{
    public GameObject gameOverPanel;

    // 1. MỚI: Biến chứa bảng tạm dừng
    public GameObject pausePanel;

    void Start()
    {
        BalloonController.score = 0;
        Time.timeScale = 1; // Đảm bảo khi bắt đầu game luôn chạy
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // --- CÁC HÀM MỚI CHO PAUSE ---

    // Hàm 1: Bấm nút Pause -> Hiện bảng, Dừng thời gian
    public void PauseGame()
    {
        pausePanel.SetActive(true); // Hiện bảng
        Time.timeScale = 0;         // Đóng băng (0 = dừng hẳn)
    }

    // Hàm 2: Bấm nút Resume -> Ẩn bảng, Chạy tiếp
    public void ResumeGame()
    {
        pausePanel.SetActive(false); // Ẩn bảng
        Time.timeScale = 1;          // Chạy tiếp (1 = tốc độ thường)
    }

    // Hàm 3: Bấm nút Home -> Về màn hình chính (Ta sẽ làm sau, giờ tạm thời cho Reset game)
    public void GoHome()
    {
        // 1. Phải mở lại thời gian (Vì game đang bị Pause = 0)
        Time.timeScale = 1;

        // 2. Chuyển sang màn hình Menu
        // (Nhớ chắc chắn tên file màn hình menu của bạn là "Menu")
        SceneManager.LoadScene("Menu");
    }
}