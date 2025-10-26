using Common.Domain;
using System.Collections.Generic;
using System.Linq;

namespace Server.SystemOperations.KlijentSO
{
    public class VratiListuKlijenataSO : SystemOperationBase
    {
        public List<Klijent> Result { get; set; }
        protected override void Execute()
        {
            Result = repository.GetAll(new Klijent()).Cast<Klijent>().ToList();
        }
    }
}
