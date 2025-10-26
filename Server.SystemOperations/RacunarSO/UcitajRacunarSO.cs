using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.SystemOperations.RacunarSO
{
    public class UcitajRacunarSO : SystemOperationBase
    {
        private Racunar computer;

        public UcitajRacunarSO(Racunar computer)
        {
            this.computer = computer;
        }

        public Racunar Result { get; set; }
        protected override void Execute()
        {
            Result = repository.Find(computer).OfType<Racunar>().First();
        }
    }
}
