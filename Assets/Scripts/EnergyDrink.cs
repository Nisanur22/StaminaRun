using UnityEngine;

// ROL 4 - DEĞERİ ARTIRAN
// Sahadaki su şişesi / enerji içeceği. Futbolcu alınca stamina artar.
public class EnergyDrink : MonoBehaviour
{
    [SerializeField] private string drinkName = "Water";
    [SerializeField] private int staminaGain = 25;

    // Veri sınıfından bir obje
    private DrinkData data;

    void Start()
    {
        // VERİ SINIFINDAN OBJE OLUŞTURMA (new)
        // Inspector'daki değerleri constructor'a veriyoruz.
        data = new DrinkData(drinkName, staminaGain);
    }

    // Collider'ın "Is Trigger" kutusu işaretli olmalı.
    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            // Stamina property'sinin setter'ı çalışır -> maxStamina'yı geçemez.
            player.Stamina += data.StaminaGain;
            Debug.Log(data.Name + " alındı! +" + data.StaminaGain + " stamina");

            // İçecek bir kere kullanılır, sonra sahneden silinir.
            Destroy(gameObject);
        }
    }
}
