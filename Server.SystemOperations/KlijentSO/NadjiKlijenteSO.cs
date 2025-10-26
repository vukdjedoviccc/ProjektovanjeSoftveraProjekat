using Common.Domain;
using System.Collections.Generic;
using System.Linq;

namespace Server.SystemOperations.KlijentSO
{
    public class NadjiKlijenteSO : SystemOperationBase
    {
        private Klijent client;

        public NadjiKlijenteSO(Klijent client)
        {
            this.client = client;
        }

        public List<Klijent> Result { get; set; }
        protected override void Execute()
        {
            Result = repository.Find(client).OfType<Klijent>().ToList();
        }
    }
}
