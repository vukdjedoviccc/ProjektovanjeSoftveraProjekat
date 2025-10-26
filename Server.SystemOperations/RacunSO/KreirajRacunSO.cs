namespace Server.SystemOperations.Racun
{
    public class KreirajRacunSO : SystemOperationBase
    {
        private Common.Domain.Racun bill;

        public KreirajRacunSO(Common.Domain.Racun bill)
        {
            this.bill = bill;
        }

        protected override void Execute()
        {
            repository.Save(bill);
            foreach (var item in bill.StavkeRacuna)
            {
                item.Racun = new Common.Domain.Racun
                {
                    RacunID = repository.GetMaxID(bill)
                };
                item.RBStavke = repository.GenerateNewID(item);
                repository.Save(item);
            }
        }
    }
}
