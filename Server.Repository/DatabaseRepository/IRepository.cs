using Common.Domain;
using System.Collections.Generic;

namespace Server.Repository.DatabaseRepository
{
    public interface IRepository<T> where T : class
    {
        void OpenConnection();
        void CloseConnection();
        void BeginTransaction();
        void Commit();
        void Rollback();
        List<IDomainObject> GetAll(IDomainObject domainObject);
        void Save(IDomainObject domainObject);
        string Delete(IDomainObject domainObject);
        List<IDomainObject> FindWithJoin(IDomainObject domainObject);
        List<IDomainObject> Find(IDomainObject domainObject);
        void Update(IDomainObject domainObject);
        int GetMaxID(IDomainObject domainObject);
        int GenerateNewID(IDomainObject domainObject);
    }
}
