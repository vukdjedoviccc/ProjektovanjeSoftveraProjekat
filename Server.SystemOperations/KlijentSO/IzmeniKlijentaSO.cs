using Common.Domain;

namespace Server.SystemOperations.KlijentSO
{
    public class IzmeniKlijentaSO : SystemOperationBase
    {
        private Klijent client;

        public IzmeniKlijentaSO(Klijent client)
        {
            this.client = client;
        }

        protected override void Execute()
        {
            repository.Update(client);
        }
    }
}
