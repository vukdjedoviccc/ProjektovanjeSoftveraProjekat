using Common.Domain;
using System.Linq;

namespace Server.SystemOperations.KlijentSO
{
    public class UcitajKlijentaSO : SystemOperationBase
    {
        private Klijent client;
        public Klijent Result { get; set; }
        public UcitajKlijentaSO(Klijent client)
        {
            this.client = client;
        }

        protected override void Execute()
        {
            Result = repository.Find(client).Cast<Klijent>().First();
        }
    }
}
