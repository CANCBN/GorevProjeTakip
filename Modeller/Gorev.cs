namespace GorevProjeTakıp.Modeller
{
    public class Gorev : IsKalemi
    {
        public string Oncelik { get; set; }

        public Gorev(string baslik, string aciklama, string oncelik = "Orta", DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            Oncelik = string.IsNullOrWhiteSpace(oncelik) ? "Orta" : oncelik.Trim();
        }

        public override int TeslimSuresiGun()
        {
            return 7;
        }

        public override string ToString()
        {
            return $"[GÖREV] {base.ToString()} | Öncelik: {Oncelik}";
        }
    }
}