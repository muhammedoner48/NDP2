using System.Collections;

namespace Proje3;

public class Yigin : IEnumerable
{
    private object?[] elemanlar = new object?[4];

    public int ElemanSayisi { get; private set; }

    public void Doldur(object? deger)
    {
        if (ElemanSayisi == elemanlar.Length)
            Array.Resize(ref elemanlar, elemanlar.Length * 2);

        elemanlar[ElemanSayisi] = deger;
        ElemanSayisi++;
    }

    public object? Cek()
    {
        object? deger = Bak();
        elemanlar[--ElemanSayisi] = null;
        return deger;
    }

    public object? Bak()
    {
        if (ElemanSayisi == 0)
            throw new InvalidOperationException("Yığın boş.");

        return elemanlar[ElemanSayisi - 1];
    }

    public void Temizle()
    {
        Array.Clear(elemanlar, 0, ElemanSayisi);
        ElemanSayisi = 0;
    }

    public object?[] Diziye()
    {
        var sonuc = new object?[ElemanSayisi];
        for (int i = 0; i < ElemanSayisi; i++)
            sonuc[i] = elemanlar[ElemanSayisi - 1 - i];

        return sonuc;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = ElemanSayisi - 1; i >= 0; i--)
            yield return elemanlar[i];
    }
}