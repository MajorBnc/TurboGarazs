namespace TurboGarazs.Models
{
    public class Auto : Jarmu
    {
        public Auto(string nev) : base(nev, "Autó", "🚗", 150)
        {
        }

        public override int Versenyez()
        {
            if (Allapot < 20)
                return 0;

            Allapot -= 10;
            Pont += 15;
            return 15;
        }
    }
}
