using System;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Common.Domain
{
    [Serializable]
    public class Specifikacija : IDomainObject
    {
        public Racunar Racunar { get; set; }
        public Komponenta Komponenta { get; set; }



        [Browsable(false)]
        public string TableName => "Specifikacija";
        [Browsable(false)]
        public string InsertValues => $"{Racunar.RacunarID}, {Komponenta.KomponentaID}";
        [Browsable(false)]
        public string WhereCondition => $"RacunarID = {Racunar.RacunarID}";
        [Browsable(false)]
        public string Alias => "s";
        [Browsable(false)]
        public string JoinTable => "Komponenta k";
        [Browsable(false)]
        public string JoinCondition => "(s.KomponentaID = k.KomponentaID)";
        [Browsable(false)]
        public string FindCondition { get; set; }
        [Browsable(false)]
        public string UpdateCondition => "";
        [Browsable(false)]
        public string IdColumnName => "";
        [Browsable(false)]
        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            Specifikacija specification = new Specifikacija
            {
                Komponenta = new Komponenta
                {
                    KomponentaID = (int)reader["KomponentaID"],
                    VrstaKomponente = (VrstaKomponente)Enum.Parse(typeof(VrstaKomponente), (string)reader["VrstaKomponente"]),
                    Opis = (string)reader["Opis"]
                }
            };
            return specification;
        }

    }
}
