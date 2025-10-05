using Microsoft.EntityFrameworkCore;
using minimalApi.Domain.Entities;
using minimalApi.Infraestructure.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Domain.Entities
{
    [TestClass]
    public class AdminTest
    {


        [TestMethod]
        public void TestSaveAdmin()
        {

            //Arrange
            var adm = new Admin
            {
                Id = 1,
                Email = "teste@teste.com",
                Perfil = "Admin",
                Password = "teste"
            };

            //Assert
            Assert.AreEqual(1, adm.Id);
            Assert.AreEqual("teste@teste.com", adm.Email);
            Assert.AreEqual("Admin", adm.Perfil);
            Assert.AreEqual("teste", adm.Password);
        }
    }
}
