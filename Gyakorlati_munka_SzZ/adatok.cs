using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlati_munka_SzZ
{
    class adatok
    {
        public adatok(string marka, string tipus, int gyarev, int üzemanyagfogyasztas, int megtettkilometerekszama  )
        {
            this.marka = marka;
            this.tipus = tipus;
            Gyarev = gyarev;
            this.üzemanyagfogyasztas = üzemanyagfogyasztas;
            this.megtettkilometerekszama = megtettkilometerekszama;
        }

        public string marka { get; set; }
        public string tipus { get; set; }

        public int Gyarev { get; set; }
        public int üzemanyagfogyasztas { get; set; }
        public int megtettkilometerekszama
        { get; set; }

        public int eletkor()
        {
            return DateTime.Now.Year - Gyarev;
        }
        public int uzemanyag_felhasznalas()
        {
            return int 
        }
        public double atlagfogyasztas_kmre()
        {
            return (double)megtettkilometerekszama / Math.Pow(uzemanyag_felhasznalas(),6.5);
        }
        public void adatkiiras()
        {
            Console.WriteLine($"Márka: {marka}");
            Console.WriteLine($"Típus: {tipus}");
            Console.WriteLine($"Gyártási év: {Gyarev}");
            Console.WriteLine($"Életkor: {eletkor()}");
            Console.WriteLine($"Fogyasztás: {atlagfogyasztas_kmre()}");
            Console.WriteLine($"Megtettkilóméter: {marka}");
            Console.WriteLine($"összesen felhasznált üzemanyag: {uzemanyag_felhasznalas()}");
            Console.WriteLine($"Átlagos felhasználás 1 km-re: {atlagfogyasztas_kmre()}");
        }
    }
    


}
