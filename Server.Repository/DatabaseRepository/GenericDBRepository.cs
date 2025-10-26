using Common.Domain;
using Server.DatabaseBroker;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Server.Repository.DatabaseRepository
{
    public class GenericDBRepository : IRepository<IDomainObject>
    {
        private Broker broker = new Broker();
        public void BeginTransaction()
        {
            broker.BeginTransaction();
        }

        public void CloseConnection()
        {
            broker.CloseConnection();
        }

        public void Commit()
        {
            broker.Commit();
        }
        public void OpenConnection()
        {
            broker.OpenConnection();
        }

        public void Rollback()
        {
            broker.Rollback();
        }

        public int GetMaxID(IDomainObject domainObject)
        {
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"SELECT MAX({domainObject.IdColumnName}) FROM {domainObject.TableName}";
            object maxId = command.ExecuteScalar();
            return (int)maxId;
        }

        public List<IDomainObject> FindWithJoin(IDomainObject domainObject)
        {
            List<IDomainObject> result = new List<IDomainObject>();
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"SELECT * FROM {domainObject.TableName} {domainObject.Alias} JOIN {domainObject.JoinTable} ON {domainObject.JoinCondition} {domainObject.FindCondition}";
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    IDomainObject rowObject = domainObject.ReadObjectRow(reader);
                    result.Add(rowObject);
                }
            }
            return result;
        }

        public List<IDomainObject> Find(IDomainObject domainObject)
        {
            List<IDomainObject> result = new List<IDomainObject>();
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"SELECT * FROM {domainObject.TableName} {domainObject.FindCondition}";
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    IDomainObject rowObject = domainObject.ReadObjectRow(reader);
                    result.Add(rowObject);
                }
            }
            return result;
        }


        public void Save(IDomainObject domainObject)
        {
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"INSERT INTO {domainObject.TableName} VALUES ({domainObject.InsertValues})";
            if (command.ExecuteNonQuery() != 1)
            {
                throw new Exception("Greska u bazi!");
            }
        }

        public void Update(IDomainObject domainObject)
        {
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"UPDATE {domainObject.TableName} SET {domainObject.UpdateCondition} WHERE {domainObject.WhereCondition}";
            if (command.ExecuteNonQuery() != 1)
            {
                throw new Exception("Greska u bazi!");
            }
        }

        public List<IDomainObject> GetAll(IDomainObject domainObject)
        {
            List<IDomainObject> result = new List<IDomainObject>();
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"SELECT * FROM {domainObject.TableName}";
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    IDomainObject rowObject = domainObject.ReadObjectRow(reader);
                    result.Add(rowObject);
                }
            }
            return result;
        }



        public string Delete(IDomainObject domainObject)
        {
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"DELETE FROM {domainObject.TableName} WHERE {domainObject.WhereCondition}";
            using (command)
            {
                command.ExecuteNonQuery();
            }
            return "Uspesno brisanje";
        }

        public int GenerateNewID(IDomainObject domainObject)
        {
            SqlCommand command = broker.CreateSqlCommand();
            command.CommandText = $"SELECT MAX({domainObject.IdColumnName}) FROM {domainObject.TableName}";
            object maxId = command.ExecuteScalar();
            if (maxId is DBNull) return 1;
            return (int)maxId + 1;
        }
    }
}
