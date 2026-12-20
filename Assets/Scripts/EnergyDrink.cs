using UnityEngine;

// ÇOCUK SINIF 2 - DEĞERİ ARTIRAN
// EnergyDrink, PitchObject'ten türer. Veri sınıfı DrinkData'yı da kullanır.
public class EnergyDrink : PitchObject
{
    [SerializeField] private string drinkName = "Water";

    private DrinkData data;

    void Start()
    {
        // VERİ SINIFINDAN OBJE (new). amount ana sınıftan gelir.
        data = new DrinkData(drinkName, amount);

        // İçecek bir kere alınır: ana sınıfa "dokununca sil" diyoruz.
        destroyOnTouch = true;
    }

    protected override void Apply(PlayerController player)
    {
        player.Stamina += data.StaminaGain;     // staminayı artır
        Debug.Log(data.Name + " alındı! +" + data.StaminaGain + " stamina");
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ": +" + amount + " stamina (" + drinkName + ")";
    }
}
