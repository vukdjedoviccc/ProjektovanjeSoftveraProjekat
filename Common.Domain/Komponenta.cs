using System;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Common.Domain
{
    [Serializable]
    public class Komponenta : IDomainObject
    {
        public int KomponentaID { get; set; }
        public VrstaKomponente VrstaKomponente { get; set; }
        public string Opis { get; set; }



        [Browsable(false)]
        public string TableName => "Komponenta";

        [Browsable(false)]
        public string InsertValues => $"'{VrstaKomponente}', '{Opis}'";
        [Browsable(false)]
        public string WhereCondition => $"KomponentaID={KomponentaID}";
        [Browsable(false)]
        public string Alias => "kom";
        [Browsable(false)]
        public string JoinTable => "";
        [Browsable(false)]
        public string JoinCondition => "";
        [Browsable(false)]
        public string FindCondition { get; set; }
        [Browsable(false)]
        public string UpdateCondition => $"VrstaKomponente='{VrstaKomponente}', Opis='{Opis}'";
        [Browsable(false)]
        public string IdColumnName => "";

        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            Komponenta komponenta = new Komponenta
            {
                KomponentaID = (int)reader["KomponentaID"],
                VrstaKomponente = (VrstaKomponente)Enum.Parse(typeof(VrstaKomponente), (string)reader["VrstaKomponente"]),
                Opis = (string)reader["Opis"],
            };
            return komponenta;
        }



    }
}
