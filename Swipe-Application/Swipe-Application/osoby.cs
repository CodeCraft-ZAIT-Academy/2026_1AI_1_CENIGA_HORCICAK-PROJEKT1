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
        string[] zena = { "Mária Sláviková", "Jana Nováková", "Eva Horváthová", "Lucia Peľumian", "Petra Bieliková" };

        public string meno { get; set; } = "";
        public int vek { get; set; }
        public string bio { get; set; } = "";
        public BitmapImage? image { get; set; }

        public osoby()
        {
            int i = random.Next(5);   // jedno číslo pre meno aj fotku
            vek = random.Next(18, 50);

            if (random.Next(2) == 0)
            {
                meno = muz[i];
                bio = "Som muž a mám rád šport a cestovanie.";
                image = NacitajFotku("muz" + (i + 1) + ".jpg");
            }
            else
            {
                meno = zena[i];
                bio = "Som žena a mám rada umenie a prírodu.";
                image = NacitajFotku("zena" + (i + 1) + ".jpg");
            }
        }

        public osoby(string meno, int vek, string bio, BitmapImage image)
        {
            this.meno = meno;
            this.vek = vek;
            this.bio = bio;
            this.image = image;
        }

        // Ak fotka neexistuje, program nespadne, len sa nezobrazí
        BitmapImage? NacitajFotku(string nazov)
        {
            try
            {
                return new BitmapImage(new Uri("pack://application:,,,/" + nazov));
            }
            catch
            {
                return null;
            }
        }


    }
}
