using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.SystemOperations.KomponentaSO
{
    public class NadjiKomponenteSO : SystemOperationBase
    {
        private Komponenta component;
        public List<Komponenta> Result { get; set; }

        public NadjiKomponenteSO(Komponenta component)
        {
            this.component = component;
        }

        protected override void Execute()
        {
            Result = repository.Find(component).OfType<Komponenta>().ToList();
        }
    }
}
