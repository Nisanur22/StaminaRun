using UnityEngine;

// ROL 3 - DEĞERİ AZALTAN
// İleri geri koşan defans oyuncusu. Futbolcuya değerse stamina düşer.
public class Defender : MonoBehaviour
{
    [SerializeField] private int staminaLoss = 20;   // her temasta ne kadar düşsün
    [SerializeField] private float speed = 2f;       // ne kadar hızlı koşsun
    [SerializeField] private float distance = 4f;    // ne kadar uzağa gidip dönsün

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Mathf.PingPong 0 ile distance arasında gidip gelen bir sayı verir.
        // Böylece defans sağa sola gidip gelir.
        float offset = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + new Vector3(offset, 0f, 0f);
    }

    // Collider'ın "Is Trigger" kutusu işaretli olmalı.
    void OnTriggerEnter(Collider other)
    {
        // Değen obje futbolcu mu? Üzerinde PlayerController var mı bakıyoruz.
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            // Stamina property'sinin setter'ı çalışır -> 0'ın altına düşemez.
            player.Stamina -= staminaLoss;
        }
    }
}
