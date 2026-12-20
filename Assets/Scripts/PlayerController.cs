using UnityEngine;

// ANA KARAKTER
// Oyuncunun klavyeyle (WASD / ok tuşları) kontrol ettiği futbolcu.
// İki korunan değeri var: Stamina ve Goals.
// IMovable interface'ini kullanır: bu yüzden Move() metodu yazmak zorunda.
public class PlayerController : MonoBehaviour, IMovable
{
    // Inspector'dan ayarlanan değerler.
    // private oldukları için başka script'ler bunları doğrudan değiştiremez,
    // [SerializeField] sayesinde Inspector'da görünürler.
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxStamina = 100;
    [SerializeField] private int startStamina = 100;
    [SerializeField] private int goalsToWin = 3;

    // Korunan değerlerin asıl saklandığı private alanlar (backing field).
    private int stamina;
    private int goals;

    // KORUNAN DEĞER 1: Stamina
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

    // KORUNAN DEĞER 2: Goals
    // Gol sayısı asla 0'ın altına düşmez, asla goalsToWin'in üstüne çıkmaz.
    public int Goals
    {
        get { return goals; }
        set
        {
            if (value < 0)
            {
                goals = 0;                // alt sınır
            }
            else if (value > goalsToWin)
            {
                goals = goalsToWin;       // üst sınır
            }
            else
            {
                goals = value;
            }

            Debug.Log("Gol: " + goals + " / " + goalsToWin);

            if (HasWon)
            {
                Debug.Log("Tebrikler, kazandın!");
            }
        }
    }

    // HESAPLANAN PROPERTY'LER (sadece get, set yok).
    // Ayrı bir değişkende saklanmazlar, her seferinde hesaplanırlar.
    public bool IsTired
    {
        get { return stamina <= 0; }
    }

    public bool HasWon
    {
        get { return goals >= goalsToWin; }
    }

    // MonoBehaviour'da constructor kullanmıyoruz; başlangıç değerleri Start()'ta verilir.
    void Start()
    {
        // Property üzerinden atıyoruz ki guard burada da çalışsın.
        Stamina = startStamina;
        Goals = 0;
    }

    void Update()
    {
        // Yorulduysa ya da kazandıysa artık hareket edemez.
        if (IsTired || HasWon)
        {
            return;
        }

        Move();
    }

    // IMovable'dan gelen metot: klavyeyle hareket
    public void Move()
    {
        // A/D veya sol/sağ ok = Horizontal, W/S veya yukarı/aşağı ok = Vertical
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(x, 0f, z);
        transform.Translate(direction * moveSpeed * Time.deltaTime);
    }
}
