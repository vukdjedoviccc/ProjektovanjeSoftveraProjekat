using Common.Domain;

namespace Server.SystemOperations.KlijentSO
{
    public class KreirajKlijentaSO : SystemOperationBase
    {
        private Klijent client;

        public KreirajKlijentaSO(Klijent klijent)
        {
            this.client = klijent;
        }

        protected override void Execute()
        {
            repository.Save(client);
        }
    }
}
