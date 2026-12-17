// ÇOCUK SINIF 1 - DEĞERİ AZALTAN
// Defender, PitchObject'ten türer. Dokunma kodunu tekrar yazmaz,
// sadece dokununca NE olacağını söyler.
public class Defender : PitchObject
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);          // ana sınıfın davranışı: Console'a yaz
        player.Stamina -= amount;    // amount ana sınıftan gelir (protected)
    }
}
