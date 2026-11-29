using System.Collections;

namespace Proje4;

public class HashTablo : IEnumerable
{
    private Kayit?[] kovalar = new Kayit?[8];

    public int ElemanSayisi { get; private set; }
    public object[] Anahtarlar
    {
        get
        {
            var sonuc = new object[ElemanSayisi];
            int indeks = 0;
            foreach (DictionaryEntry kayit in this)
                sonuc[indeks++] = kayit.Key;

            return sonuc;
        }
    }

    public object?[] Degerler
    {
        get
        {
            var sonuc = new object?[ElemanSayisi];
            int indeks = 0;
            foreach (DictionaryEntry kayit in this)
                sonuc[indeks++] = kayit.Value;

            return sonuc;
        }
    }

    public void Ekle(object anahtar, object? deger)
    {
        int indeks = HashUret(anahtar);
        for (Kayit? kayit = kovalar[indeks]; kayit != null; kayit = kayit.Sonraki)
        {
            if (Equals(kayit.Anahtar, anahtar))
                throw new ArgumentException("Bu anahtar zaten var.", nameof(anahtar));
        }

        // Yük oranı %75'i aşmadan daha büyük bir kova dizisine geç.
        if (ElemanSayisi >= kovalar.Length - kovalar.Length / 4)
        {
            KovalariBuyut();
            indeks = HashUret(anahtar);
        }

        kovalar[indeks] = new Kayit(anahtar, deger, kovalar[indeks]);
        ElemanSayisi++;
    }

    public void Sil(object anahtar)
    {
        int indeks = HashUret(anahtar);
        Kayit? onceki = null;
        for (Kayit? kayit = kovalar[indeks]; kayit != null; kayit = kayit.Sonraki)
        {
            if (!Equals(kayit.Anahtar, anahtar))
            {
                onceki = kayit;
                continue;
            }

            if (onceki == null)
                kovalar[indeks] = kayit.Sonraki;
            else
                onceki.Sonraki = kayit.Sonraki;

            ElemanSayisi--;
            return;
        }
    }

    public int HashUret(object anahtar)
    {
        ArgumentNullException.ThrowIfNull(anahtar);

        return (int)(unchecked((uint)anahtar.GetHashCode()) % (uint)kovalar.Length);
    }

    public void Temizle()
    {
        Array.Clear(kovalar);
        ElemanSayisi = 0;
    }

    public IEnumerator GetEnumerator()
    {
        foreach (Kayit? kova in kovalar)
        {
            for (Kayit? kayit = kova; kayit != null; kayit = kayit.Sonraki)
                yield return new DictionaryEntry(kayit.Anahtar, kayit.Deger);
        }
    }

    private void KovalariBuyut()
    {
        Kayit?[] eskiKovalar = kovalar;
        kovalar = new Kayit?[eskiKovalar.Length * 2];

        foreach (Kayit? kova in eskiKovalar)
        {
            Kayit? kayit = kova;
            while (kayit != null)
            {
                Kayit? sonraki = kayit.Sonraki;
                int indeks = HashUret(kayit.Anahtar);
                kayit.Sonraki = kovalar[indeks];
                kovalar[indeks] = kayit;
                kayit = sonraki;
            }
        }
    }

    private sealed class Kayit(object anahtar, object? deger, Kayit? sonraki)
    {
        public object Anahtar { get; } = anahtar;
        public object? Deger { get; } = deger;
        public Kayit? Sonraki { get; set; } = sonraki;
    }
}