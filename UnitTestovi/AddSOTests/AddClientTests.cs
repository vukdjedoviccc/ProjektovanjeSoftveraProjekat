using Common.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Server.Repository.DatabaseRepository;
using Server.SystemOperations;

namespace UnitTestovi.AddSOTests
{
    [TestClass]
    public class AddKlijentTests
    {
        private readonly Mock<IRepository<IDomainObject>> repoMock = new Mock<IRepository<IDomainObject>>();
        private SystemOperationBase so;


    }
}
