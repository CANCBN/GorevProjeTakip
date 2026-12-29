using GorevProjeTakıp.Hatalar;
using GorevProjeTakıp.Modeller;

namespace GorevProjeTakıp.Servisler
{
    public class Proje
    {
        private const int MaksimumAktifIs = 5;

        public string Ad { get; set; }
        private readonly List<Calisan> _calisanlar = new();
        private readonly List<IsKalemi> _isler = new();

        public IReadOnlyList<Calisan> Calisanlar => _calisanlar.AsReadOnly();
        public IReadOnlyList<IsKalemi> Isler => _isler.AsReadOnly();

        public Proje(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new GecersizIslemException("Proje adı boş olamaz.");
            Ad = ad.Trim();
        }

        public void CalisanEkle(Calisan calisan)
        {
            _calisanlar.Add(calisan);
        }

        public void IsEkle(IsKalemi isKalemi)
        {
            _isler.Add(isKalemi);
        }

        public Calisan CalisanBul(int id)
        {
            var calisan = _calisanlar.FirstOrDefault(c => c.Id == id);
            if (calisan == null)
                throw new GecersizIslemException($"#{id} numaralı çalışan bulunamadı.");
            return calisan;
        }

        public IsKalemi IsBul(int id)
        {
            var isKalemi = _isler.FirstOrDefault(i => i.Id == id);
            if (isKalemi == null)
                throw new GecersizIslemException($"#{id} numaralı iş kalemi bulunamadı.");
            return isKalemi;
        }

        public void IsAta(int isId, int calisanId)
        {
            var isKalemi = IsBul(isId);
            var calisan = CalisanBul(calisanId);

            if (calisan.TamamlanmamisIsSayisi() >= MaksimumAktifIs)
                throw new GecersizIslemException($"{calisan.AdSoyad} zaten maksimum ({MaksimumAktifIs}) aktif işe sahip.");

            isKalemi.Ata(calisan);
        }

        public void IsTamamla(int isId)
        {
            var isKalemi = IsBul(isId);
            isKalemi.Tamamla();
        }

        public List<IsKalemi> Ara(string anahtarKelime)
        {
            return _isler.Where(i => i.Eslesir(anahtarKelime)).ToList();
        }

        public List<IsKalemi> GecikenIsler()
        {
            return _isler.Where(i => i.GeciktiMi()).ToList();
        }
    }
}