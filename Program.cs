using karacsony;
if (!File.Exists("ajandekok.txt")){
    Console.WriteLine($"[hiba] forrásfájl nem található :(");
    return;
}
List<Ajandek> ajandekok = new List<Ajandek>();
string[] sorok = File.ReadAllLines("ajandekok.txt");
foreach (string sor in sorok){
    if (!string.IsNullOrWhiteSpace(sor)){
        ajandekok.Add(new Ajandek(sor));
    }
}
Console.WriteLine("karácsonyi ajándéknyilvántartó");
foreach (Ajandek ajandek in ajandekok){ Console.WriteLine(ajandek.ToString()); }
Console.WriteLine();
Console.WriteLine("raktárstatisztikák");
int osszesDb = ajandekok.Sum(a => a.KeszletDb);
Console.WriteLine($"összes ajándék a raktárban: {osszesDb} db");
double atlagAr = ajandekok.Average(a => a.Egysegar);
Console.WriteLine($"átlagos egységár: {atlagAr:N0} Ft");
int legolcsobbAr = ajandekok.Min(a => a.Egysegar);
Console.WriteLine($"legolcsóbb ajándék ára: {legolcsobbAr:N0} Ft");
int legnagyobbKeszlet = ajandekok.Max(a => a.KeszletDb);
Console.WriteLine($"legnagyobb készletmennyiség: {legnagyobbKeszlet} db");
int jatekDb = ajandekok.Count(a => a.Kategoria == "Játék");
Console.WriteLine($"játék kategóriájú termékek száma: {jatekDb} db");
bool vanDraga = ajandekok.Any(a => a.Egysegar > 20000);
Console.WriteLine($"van 20 000 Ft feletti ajándék? {(vanDraga ? "igen" : "nem")}");
Console.WriteLine();

Console.WriteLine("kategória kereső");
Console.Write("add meg a keresett ajándék kategóriát: ");
string keresettKategoria = Console.ReadLine() ?? "";
bool talalat = false;
foreach (Ajandek ajandek in ajandekok){
    if (ajandek.KategoriaEgyezik(keresettKategoria)){
        Console.WriteLine($"- [{ajandek.Kod}] {ajandek.Megnevezes} -> teljes készletérték: {ajandek.KeszletErtek():N0} Ft");
        talalat = true;
    }
}
if (!talalat){
    Console.WriteLine("nincs ilyen kategória a raktárban :(");
}
Console.WriteLine();

List<string> bosegesKeszletSorok = new List<string>();
foreach (Ajandek ajandek in ajandekok){
    if (ajandek.KeszletDb >= 60){
        bosegesKeszletSorok.Add(ajandek.ToString());
    }
}
string kimenetiFajl = "boseges_keszlet.txt";
File.WriteAllLines(kimenetiFajl, bosegesKeszletSorok);
Console.WriteLine($"sikeresen elmentve {bosegesKeszletSorok.Count} db legalább 60 darabos készletű ajándék a '{kimenetiFajl}' fájlba.");