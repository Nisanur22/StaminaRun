using UnityEngine;

// ABSTRACT BASE CLASS (soyut ana sınıf)
// Sahadaki, futbolcuyu etkileyen her şeyin ortak sınıfı.
// "abstract" olduğu için tek başına kullanılamaz (sahnede bir objeye eklenemez),
// sadece çocuk sınıflar (Defender, EnergyDrink, GoldenBall) kullanılır.
// Ortak kod (dokunma, GetComponent, Destroy) SADECE burada, bir kere yazılır.
public abstract class PitchObject : MonoBehaviour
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
            Debug.Log(gameObject.name + " futbolcuya dokundu.");

            // Hangi çocuk sınıfsa ONUN Apply metodu çalışır.
            Apply(player);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    // ABSTRACT METOT: gövdesi yok.
    // Ana sınıf, dokununca ne olacağını bilemez; her çocuk sınıf bunu
    // override ile yazmak ZORUNDADIR.
    protected abstract void Apply(PlayerController player);

    // VIRTUAL METOT: ana sınıfta varsayılan bir davranışı var (objenin adını verir).
    // Çocuk sınıflar override edip base.GetDescription() ile buna ekleme yapar.
    // GameManager bu metodu PitchObject dizisi (array) üzerinden çağırır.
    public virtual string GetDescription()
    {
        return gameObject.name;
    }
}
