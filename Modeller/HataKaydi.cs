namespace GorevProjeTakıp.Modeller
{
    public class HataKaydi : IsKalemi
    {
        public string EtkiSeviyesi { get; set; }

        public HataKaydi(string baslik, string aciklama, string etkiSeviyesi = "Yüksek", DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            EtkiSeviyesi = string.IsNullOrWhiteSpace(etkiSeviyesi) ? "Yüksek" : etkiSeviyesi.Trim();
        }

        public override int TeslimSuresiGun()
        {
            return 3;
        }

        public override string ToString()
        {
            return $"[HATA] {base.ToString()} | Etki: {EtkiSeviyesi}";
        }
    }
}