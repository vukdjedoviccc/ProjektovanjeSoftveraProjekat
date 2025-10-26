using Common.Domain;
using System.Collections.Generic;
using System.Linq;

namespace Server.SystemOperations.RacunarSO
{
    public class NadjiRacunareSO : SystemOperationBase
    {
        private Racunar computer;

        public NadjiRacunareSO(Racunar computer)
        {
            this.computer = computer;
        }

        public List<Racunar> Result { get; set; }
        protected override void Execute()
        {
            Result = repository.Find(computer).OfType<Racunar>().ToList();
        }
    }
}
