using System.Collections;

namespace Proje5;

public class SiraliListe : IEnumerable
{
    private DictionaryEntry[] kayitlar = new DictionaryEntry[4];

    public int ElemanSayisi { get; private set; }

    public object[] Anahtarlar
    {
        get
        {
            var sonuc = new object[ElemanSayisi];
            for (int i = 0; i < ElemanSayisi; i++)
                sonuc[i] = kayitlar[i].Key;

            return sonuc;
        }
    }

    public object?[] Degerler
    {
        get
        {
            var sonuc = new object?[ElemanSayisi];
            for (int i = 0; i < ElemanSayisi; i++)
                sonuc[i] = kayitlar[i].Value;

            return sonuc;
        }
    }

    public void Ekle(object anahtar, object? deger)
    {
        ArgumentNullException.ThrowIfNull(anahtar);
        int indeks = KonumBul(anahtar);
        if (indeks >= 0)
            throw new ArgumentException("Bu anahtar zaten var.", nameof(anahtar));

        indeks = ~indeks;
        if (ElemanSayisi == kayitlar.Length)
            Array.Resize(ref kayitlar, kayitlar.Length * 2);

        for (int i = ElemanSayisi; i > indeks; i--)
            kayitlar[i] = kayitlar[i - 1];

        kayitlar[indeks] = new DictionaryEntry(anahtar, deger);
        ElemanSayisi++;
    }

    public void Sil(object anahtar)
    {
        ArgumentNullException.ThrowIfNull(anahtar);
        int indeks = KonumBul(anahtar);
        if (indeks >= 0)
            Sil(indeks);
    }

    public void Sil(int indeks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(indeks);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(indeks, ElemanSayisi);

        for (int i = indeks; i < ElemanSayisi - 1; i++)
            kayitlar[i] = kayitlar[i + 1];

        kayitlar[--ElemanSayisi] = default;
    }

    public int HashUret(object anahtar)
    {
        ArgumentNullException.ThrowIfNull(anahtar);
        return anahtar.GetHashCode();
    }

    public void Temizle()
    {
        Array.Clear(kayitlar, 0, ElemanSayisi);
        ElemanSayisi = 0;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return kayitlar[i];
    }

    private int KonumBul(object anahtar)
    {
        int bas = 0;
        int son = ElemanSayisi - 1;
        while (bas <= son)
        {
            int orta = bas + (son - bas) / 2;
            int karsilastirma = Comparer.Default.Compare(kayitlar[orta].Key, anahtar);
            if (karsilastirma == 0)
                return orta;

            if (karsilastirma < 0)
                bas = orta + 1;
            else
                son = orta - 1;
        }

        return ~bas;
    }
}