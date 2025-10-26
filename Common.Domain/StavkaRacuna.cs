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
    public class StavkaRacuna : IDomainObject
    {
        public Racun Racun { get; set; }
        public int RBStavke { get; set; }
        public int Kolicina { get; set; } = 0;
        public double CenaStavke { get; set; }
        public Racunar Racunar { get; set; }

       
        [Browsable(false)]
        public string TableName => "StavkaRacuna";
        [Browsable(false)]
        public string InsertValues => $"{Racun.RacunID}, {RBStavke}, {Kolicina}, {CenaStavke}, {Racunar.RacunarID}";
        [Browsable(false)]
        public string WhereCondition => "";
        [Browsable(false)]
        public string FindCondition { get; set; }
        [Browsable(false)]
        public string Alias => "sr";
        [Browsable(false)]
        public string JoinTable => "";
        [Browsable(false)]
        public string JoinCondition => "";
        [Browsable(false)]
        public string UpdateCondition => "";
        [Browsable(false)]

        public string IdColumnName => "RbStavke";

        [Browsable(false)]
        public IDomainObject ReadObjectRow(SqlDataReader reader)
        {
            return null;
        }

        
        
    }
}
