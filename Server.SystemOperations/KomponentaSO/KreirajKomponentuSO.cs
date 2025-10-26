using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.SystemOperations.KomponentaSO
{
    public class KreirajKomponentuSO : SystemOperationBase
    {
        private Komponenta component;

        public KreirajKomponentuSO(Komponenta component)
        {
            this.component = component;
        }

        protected override void Execute()
        {
            repository.Save(component);
        }
    }
}
