using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.SystemOperations.SpecifikacijaSO
{
    public class NadjiSpecifikacijeSO : SystemOperationBase
    {
        private Specifikacija specification;

        public NadjiSpecifikacijeSO(Common.Domain.Specifikacija specification)
        {
            this.specification = specification;
        }

        public List<Specifikacija> Result { get; set; }
        protected override void Execute()
        {
            Result = repository.FindWithJoin(specification).OfType<Specifikacija>().ToList();
        }
    }
}
