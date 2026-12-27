using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Imaging;

namespace Swipe_Application
{
    public class osoby
    {
        static Random random = new Random();

<<<<<<< HEAD
       string[] muz = { "Adam Podpleský", "Peter Pann", "Erik Brmbo", "Marek Meliško", "Tomáš Tatar" };
        string[] fotkyMuz = { "muz1.jpg", "muz2.jpg", "muz3.jpg", "muz4.jpg", "muz5.jpg" };
        string[] zena = { "Mária Sláviková", "Jana Nováková", "Eva Horváthová", "Lucia Peľumian", "Petra Bieliková" };
        string[] fotkyZena = { "zena1.jpg", "zena2.jpg", "zena3.jpg", "zena4.jpg", "zena5.jpg" };
=======
       
        string[] muz = { "Adam Podpleský", "Peter Pann", "Erik Brmbo", "Marek Meliško", "Tomáš Tatar" };
        string[] fotkyMuz = { "muz1.jpg", "muz2.jpg", "muz3.jpg", "muz4.jpg", "muz5.jpg" };

        string[] zena = { "Mária Sláviková", "Jana Nováková", "Eva Horváthová", "Lucia Peľumian", "Petra Bieliková" };
        string[] fotkyZena = { "zena1.jpg", "zena2.jpg", "zena3.jpg", "zena4.jpg", "zena5.jpg" };

>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
        public string meno { get; set; } = "";
        public int vek { get; set; } 
        public string bio { get; set; } = "";
        public BitmapImage? image { get; set; } = null;


        public osoby()
        {
<<<<<<< HEAD
=======
            int i = random.Next(5);
            vek = random.Next(18, 50);
>>>>>>> 104906567a32051388b0be386d2b670b05c283b1

            

          int i = random.Next(0, muz.Length + zena.Length);
            if (i < muz.Length)
            {
                meno = muz[i];
<<<<<<< HEAD
                vek = random.Next(18, 50);
                bio = "Ahoj, som " + meno + " a mám rád šport a cestovanie.";
=======
                bio = "Som muž a mám rád šport a cestovanie.";
>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
                image = NacitajFotku(fotkyMuz[i]);
            }
            else
            {
                i -= muz.Length;
                meno = zena[i];
<<<<<<< HEAD
                vek = random.Next(18, 50);
                bio = "Ahoj, som " + meno + " a milujem umenie a hudbu.";
=======
                bio = "Som žena a mám rada umenie a prírodu.";
>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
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

<<<<<<< HEAD
      BitmapImage? NacitajFotku(string nazovSuboru)
        {
            try
            {
                return new BitmapImage(new Uri($"pack://application:,,,/Images/{nazovSuboru}"));
=======
        BitmapImage? NacitajFotku(string nazov)
        {
            try
            {
                return new BitmapImage(new Uri("pack://application:,,,/fotky-osoby/" + nazov));
>>>>>>> 104906567a32051388b0be386d2b670b05c283b1
            }
            catch
            {
                return null;
            }
        }
    }
}