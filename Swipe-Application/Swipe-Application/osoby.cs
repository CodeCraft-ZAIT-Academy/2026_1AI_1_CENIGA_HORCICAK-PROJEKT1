using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Imaging;

namespace Swipe_Application
{
    public class osoby
    {
        static Random random = new Random();

       
        string[] muz = { "Adam Podpleský", "Peter Pann", "Erik Brmbo", "Marek Meliško", "Tomáš Tatar" };
        string[] fotkyMuz = { "muz1.jpg", "muz2.jpg", "muz3.jpg", "muz4.jpg", "muz5.jpg" };

        string[] zena = { "Mária Sláviková", "Jana Nováková", "Eva Horváthová", "Lucia Peľumian", "Petra Bieliková" };
        string[] fotkyZena = { "zena1.jpg", "zena2.jpg", "zena3.jpg", "zena4.jpg", "zena5.jpg" };

        public string meno { get; set; } = "";
        public int vek { get; set; }
        public string bio { get; set; } = "";
        public BitmapImage? image { get; set; }

        public osoby()
        {
            int i = random.Next(5);
            vek = random.Next(18, 50);

            if (random.Next(2) == 0)
            {
                meno = muz[i];
                bio = "Som muž a mám rád šport a cestovanie.";
                image = NacitajFotku(fotkyMuz[i]);
            }
            else
            {
                meno = zena[i];
                bio = "Som žena a mám rada umenie a prírodu.";
                image = NacitajFotku(fotkyZena[i]);
            }
        }

        public osoby(string meno, int vek, string bio, BitmapImage image)
        {
            this.meno = meno;
            this.vek = vek;
            this.bio = bio;
            this.image = image;
        }

        BitmapImage? NacitajFotku(string nazov)
        {
            try
            {
                return new BitmapImage(new Uri("pack://application:,,,/fotky-osoby/" + nazov));
            }
            catch
            {
                return null;
            }
        }
    }
}