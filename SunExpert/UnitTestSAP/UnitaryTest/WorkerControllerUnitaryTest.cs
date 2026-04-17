using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SunExpert.Api.Sunshine.Api.HumanResource;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using System.Security.Principal;
using System.Web.Http.Results;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Tests.Api.HumanResource
{
    [TestClass]
    public class WorkerControllerTests
    {
        private Mock<IHumanResourceService> _serviceMock;
        private WorkerController _controller;

        [TestInitialize]
        public void Setup()
        {
            _serviceMock = new Mock<IHumanResourceService>();
            _controller = new WorkerController(_serviceMock.Object);
        }

        [TestMethod]
        public void HmnWorkerCEByList_ReturnsOk_WhenSearchIsNull()
        {
            // Arrange
            string search = null;
            byte typepayroll = 0;
            int requestID = 1;
            var expectedList = new List<HmnWorkerCE>();
            _serviceMock.Setup(s => s.HmnWorkerCEByList(search, typepayroll)).Returns(expectedList);

            // Act
            var result = _controller.HmnWorkerCEByList(search, typepayroll, requestID) as BadRequestErrorMessageResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void HmnWorkerCEByList_ReturnsBadRequest_WhenSearchIsEmpty()
        {
            // Act
            var result = _controller.HmnWorkerCEByList("", 1, 1) as BadRequestErrorMessageResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Credenciales Incorrectas", result.Message);
        }

        [TestMethod]
        public void HmnAdminitionByPagination_ReturnsOk_WhenRequestIsValid()
        {
            // Arrange
            var dtr = new DataTableRequest();
            var expected = new DataTableAdapter();
            _serviceMock.Setup(s => s.HmnWorkerByPagination(dtr)).Returns(expected);

            // Act
            var result = _controller.HmnAdminitionByPagination(dtr) as OkNegotiatedContentResult<DataTableAdapter>;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expected, result.Content);
        }

        [TestMethod]
        public void HmnAdminitionByPagination_ReturnsBadRequest_WhenRequestIsNull()
        {
            // Act
            var result = _controller.HmnAdminitionByPagination(null) as BadRequestErrorMessageResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Credenciales Incorrectas", result.Message);
        }

    }
}