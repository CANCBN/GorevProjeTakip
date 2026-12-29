namespace GorevProjeTakıp.Modeller
{
    public class Arastirma : IsKalemi
    {
        public string KonuAlani { get; set; }

        public Arastirma(string baslik, string aciklama, string konuAlani = "Genel", DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            KonuAlani = string.IsNullOrWhiteSpace(konuAlani) ? "Genel" : konuAlani.Trim();
        }

        public override int TeslimSuresiGun()
        {
            return 14;
        }

        public override string ToString()
        {
            return $"[ARAŞTIRMA] {base.ToString()} | Konu: {KonuAlani}";
        }
    }
}