using UnityEngine;

// ROL 1 - ANA KARAKTER
// Oyuncunun klavyeyle (WASD / ok tuşları) kontrol ettiği futbolcu.
// ROL 2 - KORUNAN DEĞER (Stamina) de bu sınıfın içinde.
public class PlayerController : MonoBehaviour
{
    // Inspector'dan ayarlanan değerler.
    // private oldukları için başka script'ler bunları doğrudan değiştiremez,
    // [SerializeField] sayesinde Inspector'da görünürler.
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxStamina = 100;
    [SerializeField] private int startStamina = 100;

    // Korunan değerin asıl saklandığı private alan (backing field).
    private int stamina;

    // KORUNAN DEĞER: Stamina property'si.
    // Setter'daki "guard" sayesinde stamina asla 0'ın altına düşmez,
    // asla maxStamina'nın üstüne çıkmaz.
    public int Stamina
    {
        get { return stamina; }
        set
        {
            if (value < 0)
            {
                stamina = 0;              // alt sınır
            }
            else if (value > maxStamina)
            {
                stamina = maxStamina;     // üst sınır
            }
            else
            {
                stamina = value;
            }

            Debug.Log("Stamina: " + stamina + " / " + maxStamina);

            if (IsTired)
            {
                Debug.Log("Futbolcu yoruldu! Oyun bitti.");
            }
        }
    }

    // HESAPLANAN PROPERTY (sadece get, set yok).
    // Ayrı bir değişkende saklanmaz, her seferinde stamina'dan hesaplanır.
    public bool IsTired
    {
        get { return stamina <= 0; }
    }

    // MonoBehaviour'da constructor kullanmıyoruz; başlangıç değerleri Start()'ta verilir.
    void Start()
    {
        // Doğrudan "stamina = startStamina" yazmıyoruz,
        // property üzerinden atıyoruz ki guard burada da çalışsın.
        Stamina = startStamina;
    }

    void Update()
    {
        // Yorulduysa hareket edemez.
        if (IsTired)
        {
            return;
        }

        // Klavye girişi: A/D veya sol/sağ ok = Horizontal, W/S veya yukarı/aşağı ok = Vertical
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(x, 0f, z);
        transform.Translate(direction * moveSpeed * Time.deltaTime);
    }
}
