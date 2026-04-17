using Xunit;
using SunExpert.FreshProduction.Service;
using Sunexpert.FreshProduction.Domain;


namespace UnitTextingsap.tests
{
    public class TestXUnitSAP
    {
        [Fact]
        public void Tester()
        {
            //Arrage
            var sap = new FreshProductionService();
            //instanciamos los parametros a enviar
            var obj = new PrfPackingSAP();
            var userSAP = new SunExpert.Security.Domain.SecUserSAPCE();
            
            //Act
            bool isvalid = sap.PrfPackingSAP_Save(obj, userSAP);

            //Assert
            Assert.True(isvalid);
        }

    }
}
