using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Swipe_Application
{
    public partial class MainWindow : Window
    {
        List <osoby> profily = new List<osoby>();
        List <osoby> zoznammatchov = new List<osoby>();
        Random sanca = new Random();
        int index = 0;
        public MainWindow()
        {
            InitializeComponent();
            for (int i = 0; i < 10; i++)
            {
                profily.Add(new osoby());
            }
            ZobrazProfil();
        }
        void ZobrazProfil()
        {
<<<<<<< HEAD
=======
            
            
>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
                TxtPocetMatchov.Text = "Matches: " + zoznammatchov.Count.ToString();
                if (index >= profily.Count)
                {
                    TxtMeno.Text = "Koniec profilov";
                    TxtVek.Text = "";
                    TxtBio.Text = "Prešiel si všetky profily.";
                    ImgFotka.Source = null;
                    return;
                }
<<<<<<< HEAD
                osoby aktualny = profily[index];

=======

                osoby aktualny = profily[index];

>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
                TxtMeno.Text = aktualny.meno;
                TxtVek.Text = aktualny.vek.ToString() + " rokov";
                TxtBio.Text = aktualny.bio;
                ImgFotka.Source = aktualny.image;
<<<<<<< HEAD
=======
            
>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
        }
        private void BtnLike_Click(object sender, RoutedEventArgs e)
        {
            if (index >= profily.Count) return;
            if (sanca.Next(0, 100) < 50)
            {
                zoznammatchov.Add(profily[index]);
                MessageBox.Show("Máte nový match s " + profily[index].meno + "!", "Match!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            index++;
            ZobrazProfil();
        }
        private void BtnNope_Click(object sender, RoutedEventArgs e)
        {
            if (index >= profily.Count)
            {
                return;
                
            }
            index++;
            ZobrazProfil();
        }
    }
}