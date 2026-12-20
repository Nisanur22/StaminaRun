// ÇOCUK SINIF 1 - DEĞERİ AZALTAN
// Defender, PitchObject'ten türer. Dokunma kodunu tekrar yazmaz,
// sadece dokununca NE olacağını söyler.
public class Defender : PitchObject
{
    // abstract Apply'ı doldurmak zorunda
    protected override void Apply(PlayerController player)
    {
        player.Stamina -= amount;    // amount ana sınıftan gelir (protected)
    }

    // virtual GetDescription'a ekleme yapar
    public override string GetDescription()
    {
        return base.GetDescription() + ": -" + amount + " stamina";
    }
}
