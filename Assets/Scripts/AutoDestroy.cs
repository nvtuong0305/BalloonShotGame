using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    void Start()
    {
        // Tự hủy sau 1 giây (khớp với Duration của Particle)
        Destroy(gameObject, 1f);
    }
}