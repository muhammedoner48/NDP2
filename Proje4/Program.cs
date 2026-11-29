using System.Collections;
using Proje4;

var tablo = new HashTablo();
tablo.Ekle(1, "Ali");
tablo.Ekle(9, "Ece");
tablo.Ekle(2, "Can");
Console.WriteLine($"1 ve 9 için kova indeksleri: {tablo.HashUret(1)}, {tablo.HashUret(9)}");

tablo.Sil(1);
Console.WriteLine($"Eleman sayısı: {tablo.ElemanSayisi}");
Console.WriteLine($"Anahtarlar: {string.Join(", ", tablo.Anahtarlar)}");
Console.WriteLine($"Değerler: {string.Join(", ", tablo.Degerler)}");
foreach (DictionaryEntry kayit in tablo)
    Console.WriteLine($"{kayit.Key} = {kayit.Value}");

tablo.Temizle();
Console.WriteLine($"Temizlik sonrası: {tablo.ElemanSayisi}");