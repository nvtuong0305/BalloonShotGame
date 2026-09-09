using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float tocDoBay = 2f; // Tốc độ bay (chỉnh trong Unity được)

    void Update()
    {
        // 1. Dịch chuyển đám mây sang trái
        transform.Translate(Vector3.left * tocDoBay * Time.deltaTime);

        // 2. Nếu bay lố ra khỏi màn hình bên trái (x < -10)
        // Thì dịch chuyển tức thời nó về bên phải (x = 10) để bay lại từ đầu
        if (transform.position.x < -10f)
        {
            Vector3 vitriMoi = transform.position;
            vitriMoi.x = 10f; // Đưa về bên phải
            // (Mẹo nhỏ: Random độ cao Y một chút cho tự nhiên)
            vitriMoi.y = Random.Range(-4f, 4f);
            transform.position = vitriMoi;
        }
    }
}