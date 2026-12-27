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
        public BitmapImage? image { get; set; } = null;


        public osoby()
        {

            

          int i = random.Next(0, muz.Length + zena.Length);
            if (i < muz.Length)
            {
                meno = muz[i];
                vek = random.Next(18, 50);
                bio = "Ahoj, som " + meno + " a mám rád šport a cestovanie.";
                image = NacitajFotku(fotkyMuz[i]);
            }
            else
            {
                i -= muz.Length;
                meno = zena[i];
                vek = random.Next(18, 50);
                bio = "Ahoj, som " + meno + " a milujem umenie a hudbu.";
                image = NacitajFotku(fotkyZena[i]);
            }
        }

        public osoby (string meno, int vek, string bio, BitmapImage? image)
        {
            this.meno = meno;
            this.vek = vek;
            this.bio = bio;
            this.image = image;
        }

      BitmapImage? NacitajFotku(string nazovSuboru)
        {
            try
            {
                return new BitmapImage(new Uri($"pack://application:,,,/Images/{nazovSuboru}"));
            }
            catch
            {
                return null;
            }
        }
    }
}