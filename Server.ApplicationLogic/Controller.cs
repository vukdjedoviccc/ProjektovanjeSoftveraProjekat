using Common.Domain;
using Server.SystemOperations;
using Server.SystemOperations.KlijentSO;
using Server.SystemOperations.KomponentaSO;
using Server.SystemOperations.Racun;
using Server.SystemOperations.RacunarSO;
using Server.SystemOperations.SpecifikacijaSO;
using Server.SystemOperations.ZaposleniSO;
using System.Collections.Generic;

namespace Server.ApplicationLogic
{
    public class Controller
    {
        private static Controller instance;

        private Controller()
        {

        }

        public static Controller Instance
        {
            get
            {
                if (instance == null) instance = new Controller();
                return instance;
            }
        }

        public Zaposleni LoginEmployee(Zaposleni zaposleni)
        {
            SystemOperationBase so = new NadjiZaposlenogSO(zaposleni);
            so.ExecuteTemplate();
            return ((NadjiZaposlenogSO)so).Result;
        }

        public void AddClient(Klijent klijent)
        {
            SystemOperationBase so = new KreirajKlijentaSO(klijent);
            so.ExecuteTemplate();
        }

        public List<Klijent> FindClients(Klijent client)
        {
            SystemOperationBase so = new NadjiKlijenteSO(client);
            so.ExecuteTemplate();
            return ((NadjiKlijenteSO)so).Result;
        }

        public Klijent LoadClient(Klijent client)
        {
            SystemOperationBase so = new UcitajKlijentaSO(client);
            so.ExecuteTemplate();
            return ((UcitajKlijentaSO)so).Result;
        }

        public void EditClient(Klijent client)
        {
            SystemOperationBase so = new IzmeniKlijentaSO(client);
            so.ExecuteTemplate();
        }

        public void AddComponent(Komponenta component)
        {
            SystemOperationBase so = new KreirajKomponentuSO(component);
            so.ExecuteTemplate();
        }

        public List<Komponenta> FindComponents(Komponenta component)
        {
            SystemOperationBase so = new NadjiKomponenteSO(component);
            so.ExecuteTemplate();
            return ((NadjiKomponenteSO)so).Result;
        }

        public void AddComputer(Racunar computer)
        {
            SystemOperationBase so = new KreirajRacunarSO(computer);
            so.ExecuteTemplate();
        }

        public List<Racunar> FindComputers(Racunar computer)
        {
            SystemOperationBase so = new NadjiRacunareSO(computer);
            so.ExecuteTemplate();
            return ((NadjiRacunareSO)so).Result;
        }

        public Racunar LoadComputer(Racunar computer)
        {
            SystemOperationBase so = new UcitajRacunarSO(computer);
            so.ExecuteTemplate();
            return ((UcitajRacunarSO)so).Result;
        }

        public List<Specifikacija> FindSpecifications(Specifikacija specification)
        {
            SystemOperationBase so = new NadjiSpecifikacijeSO(specification);
            so.ExecuteTemplate();
            return ((NadjiSpecifikacijeSO)so).Result;
        }

        public void EditComputer(Racunar computer)
        {
            SystemOperationBase so = new IzmeniRacunarSO(computer);
            so.ExecuteTemplate();
        }

        public string DeleteComputer(Racunar computer)
        {
            SystemOperationBase so = new ObrisiRacunarSO(computer);
            so.ExecuteTemplate();
            return ((ObrisiRacunarSO)so).Result;
        }

        public List<Klijent> GetAllClients()
        {
            SystemOperationBase so = new VratiListuKlijenataSO();
            so.ExecuteTemplate();
            return ((VratiListuKlijenataSO)so).Result;
        }

        public void AddBill(Racun bill)
        {
            SystemOperationBase so = new KreirajRacunSO(bill);
            so.ExecuteTemplate();
        }
    }
}
