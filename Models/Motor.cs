namespace TurboGarazs.Models
{
    public class Motor : Jarmu
    {
        public Motor(string nev) : base(nev, "Motor", "🏍️", 180)
        {
        }

        public override int Versenyez()
        {
            if (Allapot < 20)
                return 0;

            Allapot -= 15;
            Pont += 20;
            return 20;
        }
    }
}
