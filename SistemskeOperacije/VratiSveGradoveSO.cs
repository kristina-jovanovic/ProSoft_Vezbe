using Zajednicki.Domen;

namespace SistemskeOperacije
{
    public class VratiSveGradoveSO : ApstraktnaSO
    {
        public List<Grad> Rezultat { get; private set; }
        protected override void IzvrsiKonkretnuOperaciju()
        {
            Rezultat = broker.GetAll(new Grad()).Cast<Grad>().ToList();
        }
    }
}
