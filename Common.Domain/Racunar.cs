using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Domain
{
    [Serializable]
    public class Racunar : IDomainObject
    {
        public int RacunarID { get; set; }
        public MarkaRacunara MarkaRacunara { get; set; }
        public string NazivRacunara { get; set; }
        public string Opis { get; set; }
        public double Cena { get; set; }

        [Browsable(false)]
        public List<Komponenta> Komponente { get; set; }
        [Browsable(false)]
        public string TableName => "Racunar";
        [Browsable(false)]

        public string InsertValues => $"'{MarkaRacunara}', '{NazivRacunara}', '{Opis}', {Cena}";
        [Browsable(false)]

        public string WhereCondition => $"RacunarID = {RacunarID}";
        [Browsable(false)]

        public string Alias => "r";
        [Browsable(false)]

        public string JoinTable => "Specifikacija s";
        [Browsable(false)]

        public string JoinCondition => "";
        [Browsable(false)]

        public string FindCondition { get; set; }
        [Browsable(false)]

        public string UpdateCondition => $"Cena = {Cena}";
        [Browsable(false)]

        public string IdColumnName => "RacunarID";

        [Browsable(false)]

        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            Racunar computer = new Racunar
            {
                RacunarID = (int)reader["RacunarID"],
                MarkaRacunara = (MarkaRacunara)Enum.Parse(typeof(MarkaRacunara), (string)reader["MarkaRacunara"]),
                NazivRacunara = (string)reader["NazivRacunara"],
                Opis = (string)reader["Opis"],
                Cena = (double)reader["Cena"]
            };
            return computer;
        }

        public override string ToString()
        {
            return $"{MarkaRacunara} {NazivRacunara}"; 
        }
    }
}
