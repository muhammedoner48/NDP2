using Proje1;

var liste = new DiziListe(2);
liste.SonaEkle(30);
liste.SonaEkle(10);
liste.ArayaEkle(1, 20);
liste.SonaEkle(40);
Console.WriteLine($"20 var mı? {liste.VarMi(20)}");
Console.WriteLine($"20'nin indeksi: {liste.Bul(20)}");

liste.Sil(indeks: 1);
liste.Sil(deger: 40);
liste[0] = 25;
liste.Sirala();
liste.TerCevir();
Console.WriteLine($"Eleman sayısı: {liste.ElemanSayisi}");
foreach (object? eleman in liste)
    Console.WriteLine(eleman);

liste.Temizle();
Console.WriteLine($"Temizlik sonrası: {liste.ElemanSayisi}");
