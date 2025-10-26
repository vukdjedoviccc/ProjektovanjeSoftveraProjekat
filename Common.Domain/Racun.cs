using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Common.Domain
{
    [Serializable]
    public class Racun : IDomainObject
    {
        public int RacunID { get; set; }
        public DateTime DatumIVreme { get; set; }
        public int UkupnaKolicina { get; set; }
        public double CenaBezPDV { get; set; }
        public int PDV { get; set; }
        public double CenaSaPDV { get; set; }
        public Klijent Klijent { get; set; }
        public Zaposleni Zaposleni { get; set; }

        [Browsable(false)]
        public List<StavkaRacuna> StavkeRacuna { get; set; }

        [Browsable(false)]
        public string DateString { get; set; }

        [Browsable(false)]
        public string TableName => "Racun";

        [Browsable(false)]
        public string InsertValues => $"'{DateString}', {UkupnaKolicina}, {CenaBezPDV}, {PDV}, {CenaSaPDV}, {Klijent.KlijentID}, {Zaposleni.ZaposleniID}";

        [Browsable(false)]
        public string WhereCondition => "";

        [Browsable(false)]
        public string Alias => "r";

        [Browsable(false)]
        public string JoinTable => "";

        [Browsable(false)]
        public string JoinCondition => "";

        [Browsable(false)]
        public string FindCondition => "";

        [Browsable(false)]
        public string UpdateCondition => "";

        [Browsable(false)]
        public string IdColumnName => "RacunID";

        [Browsable(false)]
        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            return null;
        }
    }
}
