using System.Collections;

namespace Proje6;

public class Liste<T> : IEnumerable<T>
{
    private T[] elemanlar;

    public int ElemanSayisi { get; private set; }

    public Liste(int kapasite = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(kapasite);
        elemanlar = new T[kapasite];
    }

    public void Ekle(T deger) => Ekle(ElemanSayisi, deger);

    public void Ekle(int indeks, T deger)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(indeks);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(indeks, ElemanSayisi);

        if (ElemanSayisi == elemanlar.Length)
            Array.Resize(ref elemanlar, Math.Max(4, elemanlar.Length * 2));

        for (int i = ElemanSayisi; i > indeks; i--)
            elemanlar[i] = elemanlar[i - 1];

        elemanlar[indeks] = deger;
        ElemanSayisi++;
    }

    public void Sil(int indeks)
    {
        IndeksiKontrolEt(indeks);

        for (int i = indeks; i < ElemanSayisi - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        elemanlar[--ElemanSayisi] = default!;
    }

    public void Sil(T deger)
    {
        int indeks = Bul(deger);
        if (indeks >= 0)
            Sil(indeks);
    }

    public bool VarMi(T deger) => Bul(deger) >= 0;

    public int Bul(T deger)
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            if (EqualityComparer<T>.Default.Equals(elemanlar[i], deger))
                return i;
        }

        return -1;
    }

    public void Temizle()
    {
        Array.Clear(elemanlar, 0, ElemanSayisi);
        ElemanSayisi = 0;
    }

    public void Sirala()
    {
        // eklemeli sıralama
        for (int i = 1; i < ElemanSayisi; i++)
        {
            T deger = elemanlar[i];
            int hedef = i;
            while (hedef > 0 && Comparer<T>.Default.Compare(elemanlar[hedef - 1], deger) > 0)
                hedef--;

            for (int j = i; j > hedef; j--)
                elemanlar[j] = elemanlar[j - 1];

            elemanlar[hedef] = deger;
        }
    }

    public void TerCevir()
    {
        for (int i = 0; i < ElemanSayisi / 2; i++)
        {
            int diger = ElemanSayisi - 1 - i;
            (elemanlar[i], elemanlar[diger]) = (elemanlar[diger], elemanlar[i]);
        }
    }

    public T this[int indeks]
    {
        get
        {
            IndeksiKontrolEt(indeks);
            return elemanlar[indeks];
        }
        set
        {
            IndeksiKontrolEt(indeks);
            elemanlar[indeks] = value;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return elemanlar[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void IndeksiKontrolEt(int indeks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(indeks);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(indeks, ElemanSayisi);
    }
}