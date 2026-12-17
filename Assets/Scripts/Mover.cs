using UnityEngine;

// Objeyi sağa sola gidip getirir.
// Eskiden Defender'ın içindeydi; Defender sadece "dokununca ne olur"u
// söylesin diye hareketi ayrı bir script'e taşıdık.
public class Mover : MonoBehaviour
{
    [SerializeField] private float speed = 2f;      // ne kadar hızlı
    [SerializeField] private float distance = 4f;   // ne kadar uzağa gidip dönsün

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Mathf.PingPong 0 ile distance arasında gidip gelen bir sayı verir.
        float offset = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + new Vector3(offset, 0f, 0f);
    }
}
