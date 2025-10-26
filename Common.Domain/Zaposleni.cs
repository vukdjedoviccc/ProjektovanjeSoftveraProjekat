using System;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Common.Domain
{
    [Serializable]
    public class Zaposleni : IDomainObject
    {
        public int ZaposleniID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }



        [Browsable(false)]
        public string TableName => "Zaposleni";
        [Browsable(false)]
        public string InsertValues => "";
        [Browsable(false)]
        public string WhereCondition => "";
        [Browsable(false)]
        public string FindCondition => "";
        [Browsable(false)]
        public string Alias => "";
        [Browsable(false)]
        public string JoinTable => "";
        [Browsable(false)]
        public string JoinCondition => "";
        [Browsable(false)]
        public string UpdateCondition => "";
        [Browsable(false)]

        public string IdColumnName => "";

        [Browsable(false)]
        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            Zaposleni zaposleni = new Zaposleni
            {
                ZaposleniID = (int)reader["ZaposleniID"],
                Ime = (string)reader["Ime"],
                Prezime = (string)reader["Prezime"],
                Username = (string)reader["Username"],
                Password = (string)reader["Password"]
            };
            return zaposleni;
        }

        public override string ToString()
        {
            return $"{Ime} {Prezime}";
        }
    }
}
