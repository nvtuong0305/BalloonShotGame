using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class BalloonController : MonoBehaviour
{
    public float upSpeed;
    public GameObject explosionPrefab;

    // --- SỬA Ở ĐÂY ---
    // Thêm chữ 'public' để các script khác (như GameManager) có thể chỉnh sửa nó
    public static int score = 0;
    // -----------------

    AudioSource audioSource;
    TextMeshProUGUI scoreText;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Tự động tìm cái chữ có tên "scoreText"
        GameObject textObj = GameObject.Find("scoreText");
        if (textObj != null)
        {
            scoreText = textObj.GetComponent<TextMeshProUGUI>();
            // Cập nhật điểm ngay khi sinh ra để đảm bảo số điểm hiển thị đúng
            scoreText.text = score.ToString();
        }
    }

    private void Start()
    {
        // Random màu sắc
        GetComponent<SpriteRenderer>().color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.8f, 1f);
    }

    private void Update()
    {
        // Nếu bóng bay cao quá 7 (lên đỉnh màn hình)
        if (transform.position.y > 7f)
        {
            // Báo Game Over
            // Lưu ý: Đảm bảo script quản lý của bạn tên đúng là GameManagerScript
            GameManagerScript gameManager = FindFirstObjectByType<GameManagerScript>();
            if (gameManager != null)
            {
                gameManager.GameOver();
            }

            // Hủy quả bóng này đi
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        // Di chuyển bóng lên trên
        transform.Translate(0, upSpeed, 0);
    }

    private void OnMouseDown()
    {
        // 1. Cộng điểm
        score++;
        if (scoreText != null) scoreText.text = score.ToString();

        // 2. Tạo hiệu ứng nổ
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // 3. Âm thanh và ẩn bóng
        if (audioSource) audioSource.Play();
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 0.5f);
    }
}