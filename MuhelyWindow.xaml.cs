using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class MuhelyWindow : Window
    {
        private readonly Jarmu jarmu;

        public MuhelyWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;
            AdatokFrissitese();
        }

        private void AdatokFrissitese()
        {
            NevText.Text = jarmu.Nev;
            AllapotText.Text = "Jelenlegi állapot: " + jarmu.Allapot + " / 100";
        }

        private void Javit_Click(object sender, RoutedEventArgs e)
        {
            jarmu.Javit();
            DialogResult = true;
        }

        private void Megse_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
