// INTERFACE
// "Hareket edebilen" her sınıfın uyması gereken bir sözleşme.
// Bu interface'i kullanan sınıf, Move() adında bir metot yazmak ZORUNDADIR.
// Interface'te metodun sadece adı var, içi (gövdesi) yok.
// Kullanan sınıflar: PlayerController (klavyeyle hareket) ve Mover (sağa sola hareket).
public interface IMovable
{
    void Move();
}
