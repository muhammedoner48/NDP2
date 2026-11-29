using Proje2;

var kuyruk = new Kuyruk();
kuyruk.KuyrugaGir("Ali");
kuyruk.KuyrugaGir("Ece");
kuyruk.KuyrugaGir("Can");
Console.WriteLine($"Sıradaki: {kuyruk.Bak()}");
Console.WriteLine($"Çıkan: {kuyruk.KuyruktanCik()}");

kuyruk.KuyrugaGir("Deniz");
kuyruk.KuyrugaGir("Elif");
kuyruk.KuyrugaGir("Mert");
kuyruk.KuyrugaGir("Ada");
Console.WriteLine($"Eleman sayısı: {kuyruk.ElemanSayisi}");
Console.WriteLine($"Dizi: {string.Join(", ", kuyruk.Diziye())}");
foreach (object? eleman in kuyruk)
    Console.WriteLine(eleman);

kuyruk.Temizle();
Console.WriteLine($"Temizlik sonrası: {kuyruk.ElemanSayisi}");
