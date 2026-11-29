using System.Collections;

namespace Proje2;

public class Kuyruk : IEnumerable
{
    private object?[] elemanlar = new object?[4];
    private int bas;

    public int ElemanSayisi { get; private set; }

    public void KuyrugaGir(object? deger)
    {
        if (ElemanSayisi == elemanlar.Length)
        {
            var yeniDizi = new object?[elemanlar.Length * 2];
            SiraylaKopyala(yeniDizi);
            elemanlar = yeniDizi;
            bas = 0;
        }

        elemanlar[FizikselIndeks(ElemanSayisi)] = deger;
        ElemanSayisi++;
    }

    public object? KuyruktanCik()
    {
        object? deger = Bak();
        elemanlar[bas] = null;
        bas = FizikselIndeks(1);
        ElemanSayisi--;
        return deger;
    }

    public object? Bak()
    {
        if (ElemanSayisi == 0)
            throw new InvalidOperationException("Kuyruk boş.");

        return elemanlar[bas];
    }

    public void Temizle()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            elemanlar[FizikselIndeks(i)] = null;

        bas = 0;
        ElemanSayisi = 0;
    }

    public object?[] Diziye()
    {
        var sonuc = new object?[ElemanSayisi];
        SiraylaKopyala(sonuc);
        return sonuc;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return elemanlar[FizikselIndeks(i)];
    }

    // dizin sona gelince başta boşalan hücrelerden devam edilir
    private int FizikselIndeks(int sira) => (int)(((long)bas + sira) % elemanlar.Length);

    private void SiraylaKopyala(object?[] hedef)
    {
        for (int i = 0; i < ElemanSayisi; i++)
            hedef[i] = elemanlar[FizikselIndeks(i)];
    }
}
