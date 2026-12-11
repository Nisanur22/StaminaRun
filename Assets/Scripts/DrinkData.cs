// ROL 5 - VERİ SINIFI (DATA CLASS)
// Normal bir C# sınıfı: MonoBehaviour DEĞİL, bu yüzden "using UnityEngine" ve
// ": MonoBehaviour" yok. Sahnedeki bir objeye eklenmez, "new" ile oluşturulur.
public class DrinkData
{
    // Private alanlar
    private string name;
    private int staminaGain;

    // Property'ler (sadece get: oluşturulduktan sonra dışarıdan değiştirilemez)
    public string Name
    {
        get { return name; }
    }

    public int StaminaGain
    {
        get { return staminaGain; }
    }

    // Parametreli constructor
    public DrinkData(string name, int staminaGain)
    {
        this.name = name;

        // Küçük bir kontrol: içecek staminayı azaltamaz.
        if (staminaGain < 0)
        {
            staminaGain = 0;
        }
        this.staminaGain = staminaGain;
    }
}
