using UnityEngine;

// Objeyi sağa sola gidip getirir (defanslarda kullanılıyor).
// IMovable interface'ini kullanır: bu yüzden Move() metodu yazmak zorunda.
public class Mover : MonoBehaviour, IMovable
{
    [SerializeField] private float speed = 2f;      // ne kadar hızlı
    [SerializeField] private float distance = 4f;   // ne kadar uzağa gidip dönsün

    private Vector3 startPosition;

    void Start()
    {
        // Başlangıç yeri bir kere kaydedilir; hareket hep buna göre yapılır.
        startPosition = transform.position;
    }

    void Update()
    {
        Move();
    }

    // IMovable'dan gelen metot
    public void Move()
    {
        // Mathf.PingPong 0 ile distance arasında gidip gelen bir sayı verir.
        float offset = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + new Vector3(offset, 0f, 0f);
    }
}
