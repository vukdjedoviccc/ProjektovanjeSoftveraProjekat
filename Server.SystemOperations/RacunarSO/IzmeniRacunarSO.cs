using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.SystemOperations.RacunarSO
{
    public class IzmeniRacunarSO : SystemOperationBase
    {
        private Racunar computer;

        public IzmeniRacunarSO(Racunar computer)
        {
            this.computer = computer;
        }

        protected override void Execute()
        {
            repository.Update(computer);
        }
    }
}
