namespace Zajednicki.Komunikacija
{
    public class Odgovor
    {
        public object Objekat { get; set; }
        public bool Uspesno { get; set; } = true;
        public string? PorukaOGresci { get; set; }
    }
}
