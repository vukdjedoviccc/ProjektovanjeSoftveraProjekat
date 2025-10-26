using Common.Domain;
using System.Linq;

namespace Server.SystemOperations.ZaposleniSO
{
    public class NadjiZaposlenogSO : SystemOperationBase
    {
        private Zaposleni employee;

        public NadjiZaposlenogSO(Zaposleni zaposleni)
        {
            this.employee = zaposleni;
        }

        public Zaposleni Result { get; private set; }
        protected override void Execute()
        {
            foreach (Zaposleni zap in repository.GetAll(new Zaposleni()).OfType<Zaposleni>().ToList())
            {
                if (zap.Username == employee.Username && zap.Password == employee.Password)
                {
                    employee.ZaposleniID = zap.ZaposleniID;
                    employee.Ime = zap.Ime;
                    employee.Prezime = zap.Prezime;
                    Result = employee;
                }
            }
        }
    }
}
