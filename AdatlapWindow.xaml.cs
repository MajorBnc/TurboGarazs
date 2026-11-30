using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class AdatlapWindow : Window
    {
        private readonly Jarmu jarmu;

        public AdatlapWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;
            AdatokFrissitese();
        }

        private void AdatokFrissitese()
        {
            NevText.Text = "Név: " + jarmu.Nev;
            TipusText.Text = "Típus: " + jarmu.Tipus;
            SebessegText.Text = "Sebesség: " + jarmu.Sebesseg + " km/h";
            AllapotText.Text = "Állapot: " + jarmu.Allapot + " / 100";
            PontText.Text = "Pont: " + jarmu.Pont;
        }

        private void Bezar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
