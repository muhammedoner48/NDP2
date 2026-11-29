using Proje6;

var liste = new Liste<int>(2);
liste.Ekle(30);
liste.Ekle(10);
liste.Ekle(indeks: 1, deger: 20);
liste.Ekle(40);
Console.WriteLine($"20 var mı? {liste.VarMi(20)}");
Console.WriteLine($"20'nin indeksi: {liste.Bul(20)}");

liste.Sil(indeks: 1);
liste.Sil(deger: 40);
liste[0] = 25;
liste.Sirala();
liste.TerCevir();
Console.WriteLine($"Eleman sayısı: {liste.ElemanSayisi}");
foreach (int eleman in liste)
    Console.WriteLine(eleman);

liste.Temizle();
Console.WriteLine($"Temizlik sonrası: {liste.ElemanSayisi}");