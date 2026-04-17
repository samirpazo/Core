using Microsoft.VisualStudio.TestTools.UnitTesting;
using SunExpert.Api.Sunshine.Api.HumanResource;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Service;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Results;

namespace UnitTestSE.IntegrationTest
{
    [TestClass]
    public class WorkerControllerIntegrationTests
    {
        private WorkerController _controller;
        private IHumanResourceService _realService; // Servicio real, no mock

        [TestInitialize]
        public void Setup()
        {
            // Aquí deberías inicializar el servicio real, por ejemplo:
            // _realService = new HumanResourceService(new TuDbContextDePruebas());
            // O usar tu contenedor de dependencias para obtenerlo
            _realService = new HumanResourceService(); // Ejemplo, ajusta según tu proyecto
            _controller = new WorkerController(_realService);
        }

        [TestMethod]
        public void HmnWorkerCEByList_Integration_ReturnsWorkersFromDatabase()
        {
            // Arrange
            string search = "Juan"; // Debe existir en la BD de pruebas
            byte typepayroll = 1;
            int requestID = 1;

            // Act
            var result = _controller.HmnWorkerCEByList(search, typepayroll, requestID) as OkNegotiatedContentResult<List<HmnWorkerCE>>;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Content.Count > 0); // Esperas que existan resultados reales
            //Assert.IsTrue(result.Content.Any(w => w.AreID > 0)); // Ejemplo de validación real
            //Assert.AreEqual(0, result.Content.Count);
        }
    }
}
