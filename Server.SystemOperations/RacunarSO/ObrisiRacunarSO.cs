using Common.Domain;

namespace Server.SystemOperations.RacunarSO
{
    public class ObrisiRacunarSO : SystemOperationBase
    {
        private Racunar computer;

        public ObrisiRacunarSO(Racunar computer)
        {
            this.computer = computer;
        }

        public string Result { get; set; }

        protected override void Execute()
        {
            repository.Delete(new Specifikacija { Racunar = computer });
            Result = repository.Delete(computer);
        }
    }
}
