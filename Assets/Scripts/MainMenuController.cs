using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện để quản lý màn chơi

public class MainMenuController : MonoBehaviour
{
    public void BatDauGame()
    {
        // Lệnh này sẽ mở màn chơi chính
        // QUAN TRỌNG: Hãy nhớ tên màn chơi game của bạn là gì ("Game" hay "SampleScene"?)
        SceneManager.LoadScene("Game");
    }
}