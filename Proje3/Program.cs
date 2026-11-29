using Proje3;

var yigin = new Yigin();
yigin.Doldur(10);
yigin.Doldur(20);
yigin.Doldur(30);
Console.WriteLine($"Üstteki: {yigin.Bak()}");
Console.WriteLine($"Çıkan: {yigin.Cek()}");
Console.WriteLine($"Eleman sayısı: {yigin.ElemanSayisi}");
Console.WriteLine($"Dizi: {string.Join(", ", yigin.Diziye())}");

foreach (object? eleman in yigin)
    Console.WriteLine(eleman);

yigin.Temizle();
Console.WriteLine($"Temizlik sonrası: {yigin.ElemanSayisi}");