using System;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Common.Domain
{
    [Serializable]
    public class Klijent : IDomainObject
    {
        public int KlijentID { get; set; }
        public string PIB { get; set; }
        public string NazivKlijenta { get; set; }
        public string Email { get; set; }
        public string BrojTelefona { get; set; }



        [Browsable(false)]
        public string TableName => "Klijent";
        [Browsable(false)]
        public string InsertValues => $"'{PIB}', '{NazivKlijenta}', '{Email}', '{BrojTelefona}'";
        [Browsable(false)]
        public string WhereCondition => $"KlijentID = {KlijentID}";
        [Browsable(false)]
        public string FindCondition { get; set; }
        [Browsable(false)]
        public string Alias => "k";
        [Browsable(false)]
        public string JoinTable => "";
        [Browsable(false)]
        public string JoinCondition => "";
        [Browsable(false)]
        public string UpdateCondition => $"PIB = '{PIB}', NazivKlijenta = '{NazivKlijenta}', Email = '{Email}', BrojTelefona = '{BrojTelefona}'";
        [Browsable(false)]

        public string IdColumnName => "";

        [Browsable(false)]
        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            Klijent klijent = new Klijent
            {
                KlijentID = (int)reader["KlijentID"],
                PIB = (string)reader["PIB"],
                NazivKlijenta = (string)reader["NazivKlijenta"],
                Email = (string)reader["Email"],
                BrojTelefona = (string)reader["BrojTelefona"]
            };
            return klijent;
        }

        public override string ToString()
        {
            return $"{NazivKlijenta}";
        }
    }
}
