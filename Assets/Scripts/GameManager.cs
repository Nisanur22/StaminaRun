using UnityEngine;

// Oyun başında sahadaki bütün objeleri listeleyen yönetici.
// Base class tipinde bir DİZİ (array) tutar: içinde Defender, EnergyDrink
// ve GoldenBall objeleri karışık olarak durur.
public class GameManager : MonoBehaviour
{
    // PitchObject tipinde dizi. Inspector'da sahadaki objeleri buraya sürükle.
    [SerializeField] private PitchObject[] pitchObjects;

    void Start()
    {
        Debug.Log("--- Saha raporu: " + pitchObjects.Length + " obje ---");

        // Dizideki her obje için virtual GetDescription() metodu çağrılır.
        // Dizinin tipi PitchObject olsa da, her objenin KENDİ (override edilmiş)
        // versiyonu çalışır. Buna polymorphism (çok biçimlilik) denir.
        foreach (PitchObject obj in pitchObjects)
        {
            Debug.Log(obj.GetDescription());
        }
    }
}
