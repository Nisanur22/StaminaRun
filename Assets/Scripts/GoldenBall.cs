using UnityEngine;

// ÇOCUK SINIF 3 - GOL KAZANDIRAN
// Sahadaki altın top. Futbolcu alınca gol sayısı artar, top kaybolur.
// Yeterli gole ulaşınca oyun kazanılır.
public class GoldenBall : PitchObject
{
    void Start()
    {
        // Top bir kere alınır.
        destroyOnTouch = true;
    }

    protected override void Apply(PlayerController player)
    {
        player.Goals += amount;    // Goals property'sinin guard'ı çalışır
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ": +" + amount + " gol";
    }
}
