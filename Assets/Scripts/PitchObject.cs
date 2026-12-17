using UnityEngine;

// BASE CLASS (ana sınıf)
// Sahadaki, futbolcuyu etkileyen her şeyin ortak sınıfı.
// Defender ve EnergyDrink bu sınıftan türer (inheritance).
// Ortak kod (dokunma, GetComponent, Destroy) SADECE burada, bir kere yazılır.
public class PitchObject : MonoBehaviour
{
    // protected: dışarıdan erişilemez ama çocuk sınıflar kullanabilir.
    // [SerializeField] sayesinde Inspector'da da görünür.
    [SerializeField] protected int amount = 10;

    // Dokunulunca obje silinsin mi? Çocuk sınıf isterse true yapar.
    protected bool destroyOnTouch = false;

    // ORTAK DOKUNMA KODU: çocuk sınıflarda tekrar yazılmaz.
    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            // Hangi çocuk sınıfsa ONUN Apply metodu çalışır.
            Apply(player);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    // VIRTUAL METOT: çocuk sınıflar bunu override edip kendi davranışını yazar.
    // Buradaki ortak davranış: sadece Console'a bilgi yazmak.
    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(gameObject.name + " futbolcuya dokundu.");
    }
}
