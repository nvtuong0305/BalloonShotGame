using UnityEngine;
using System.Collections;

public class BalloonSpawner : MonoBehaviour
{
    public GameObject balloonPrefab; // Nơi chứa bản thiết kế quả bóng
    public float spawnTime = 1f;     // Thời gian chờ giữa 2 lần sinh bóng (1 giây)

    void Start()
    {
        // Bắt đầu quy trình sinh bóng
        StartCoroutine(SpawnBalloons());
    }

    IEnumerator SpawnBalloons()
    {
        while (true) // Lặp lại mãi mãi
        {
            // 1. Tạo vị trí ngẫu nhiên theo chiều ngang (trục X)
            // Giá trị -2.5f đến 2.5f thường là vừa với màn hình điện thoại dọc
            float randomX = Random.Range(-2.0f, 2.0f);

            // Vị trí xuất hiện: X ngẫu nhiên, Y = -6 (dưới đáy màn hình)
            Vector2 spawnPos = new Vector2(randomX, -6f);

            // 2. Sinh ra quả bóng từ Prefab tại vị trí vừa tính
            Instantiate(balloonPrefab, spawnPos, Quaternion.identity);

            // 3. Đợi 1 khoảng thời gian rồi mới lặp lại
            yield return new WaitForSeconds(spawnTime);
        }
    }
}