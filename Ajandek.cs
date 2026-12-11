using System;

namespace KaracsonyiAjandeknyilvantarto
{
    public class Ajandek
    {
        // tulajdonsagok
        public string Kod { get; set; }
        public string Megnevezes { get; set; }
        public string Kategoria { get; set; }
        public int Egysegar { get; set; }
        public int KeszletDb { get; set; }

        // konstruktor
        public Ajandek(string sor)
        {
            string[] adatok = sor.Split(';');
            Kod = adatok[0];
            Megnevezes = adatok[1];
            Kategoria = adatok[2];
            Egysegar = int.Parse(adatok[3]);
            KeszletDb = int.Parse(adatok[4]);
        }

        // metodusok
        public int KeszletErtek()
        {
            return Egysegar * KeszletDb;
        }

        public bool KategoriaEgyezik(string keresettKategoria)
        {
            return Kategoria.Equals(keresettKategoria, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"[{Kod}] {Megnevezes} ({Kategoria}) - Ár: {Egysegar} Ft | Készlet: {KeszletDb} db";
        }
    }
}