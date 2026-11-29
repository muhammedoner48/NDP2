using System.Collections;
using Proje5;

var liste = new SiraliListe();
liste.Ekle(30, "Ali");
liste.Ekle(10, "Ece");
liste.Ekle(20, "Can");
liste.Ekle(40, "Ada");
Console.WriteLine($"Anahtarlar: {string.Join(", ", liste.Anahtarlar)}");
Console.WriteLine($"Değerler: {string.Join(", ", liste.Degerler)}");
Console.WriteLine($"20'nin hash kodu: {liste.HashUret(20)}");

liste.Sil(anahtar: 20);
liste.Sil(indeks: 0);
Console.WriteLine($"Eleman sayısı: {liste.ElemanSayisi}");
foreach (DictionaryEntry kayit in liste)
    Console.WriteLine($"{kayit.Key} = {kayit.Value}");

liste.Temizle();
Console.WriteLine($"Temizlik sonrası: {liste.ElemanSayisi}");