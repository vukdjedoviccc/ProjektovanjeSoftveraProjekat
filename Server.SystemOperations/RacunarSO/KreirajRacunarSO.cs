using Common.Domain;

namespace Server.SystemOperations.RacunarSO
{
    public class KreirajRacunarSO : SystemOperationBase
    {
        private Racunar computer;

        public KreirajRacunarSO(Racunar computer)
        {
            this.computer = computer;
        }

        protected override void Execute()
        {
            repository.Save(computer);
            foreach (var component in computer.Komponente)
            {
                Specifikacija specification = new Specifikacija
                {
                    Racunar = new Racunar
                    {
                        RacunarID = repository.GetMaxID(computer)
                    },
                    Komponenta = component
                };
                repository.Save(specification);
            }
        }
    }
}
