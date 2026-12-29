using GorevProjeTakıp.Arayuzler;
using GorevProjeTakıp.Hatalar;

namespace GorevProjeTakıp.Modeller
{
    public abstract class IsKalemi : IAranabilir
    {
        private static int _sayac = 1;

        private readonly int _id;
        private string _baslik = string.Empty;
        private string _aciklama = string.Empty;
        private readonly DateTime _olusturmaTarihi;
        private IsDurumu _durum;
        private Calisan? _atananCalisan;

        public int Id => _id;

        public string Baslik
        {
            get => _baslik;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("İş başlığı boş olamaz.");
                _baslik = value.Trim();
            }
        }

        public string Aciklama
        {
            get => _aciklama;
            set => _aciklama = value?.Trim() ?? string.Empty;
        }

        public DateTime OlusturmaTarihi => _olusturmaTarihi;
        public IsDurumu Durum => _durum;
        public Calisan? AtananCalisan => _atananCalisan;

        public DateTime SonTarih => OlusturmaTarihi.AddDays(TeslimSuresiGun());

        protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
        {
            _id = _sayac++;
            Baslik = baslik;
            Aciklama = aciklama;
            _olusturmaTarihi = olusturmaTarihi ?? DateTime.Today;
            _durum = IsDurumu.Yapilacak;
        }

        public abstract int TeslimSuresiGun();

        public bool GeciktiMi()
        {
            return _durum != IsDurumu.Tamamlandi && DateTime.Today > SonTarih.Date;
        }

        public void Ata(Calisan calisan)
        {
            if (_durum == IsDurumu.Tamamlandi)
                throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

            _atananCalisan = calisan;
            _durum = IsDurumu.DevamEdiyor;
            calisan.IsEkle(this);
        }

        public void Tamamla()
        {
            if (_atananCalisan == null)
                throw new GecersizIslemException("Atanmamış bir iş tamamlanamaz.");

            if (_durum == IsDurumu.Tamamlandi)
                throw new GecersizIslemException("Bu iş zaten tamamlanmış.");

            _durum = IsDurumu.Tamamlandi;
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return false;
            return Baslik.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase)
                || Aciklama.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string atanan = _atananCalisan != null ? _atananCalisan.AdSoyad : "Atanmadı";
            string gecikme = GeciktiMi() ? " [GECİKTİ]" : "";
            return $"[#{Id}] {Baslik} | Durum: {Durum} | Atanan: {atanan} | Son Tarih: {SonTarih:dd.MM.yyyy}{gecikme}";
        }
    }
}