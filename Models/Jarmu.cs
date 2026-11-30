namespace TurboGarazs.Models
{
    public class Jarmu
    {
        public string Nev { get; set; }
        public string Tipus { get; set; }
        public string Ikon { get; set; }
        public int Sebesseg { get; set; }
        public int Allapot { get; set; }
        public int Pont { get; set; }

        public Jarmu(string nev, string tipus, string ikon, int sebesseg)
        {
            Nev = nev;
            Tipus = tipus;
            Ikon = ikon;
            Sebesseg = sebesseg;
            Allapot = 100;
            Pont = 0;
        }

        public virtual int Versenyez()
        {
            if (Allapot < 20)
                return 0;

            Allapot -= 10;
            Pont += 10;
            return 10;
        }

        public void Javit()
        {
            Allapot += 25;
            if (Allapot > 100)
                Allapot = 100;
        }
    }
}
