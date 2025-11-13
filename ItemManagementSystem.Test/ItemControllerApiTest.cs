using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ItemManagementSystem.API.Controllers;
using ItemManagementSystem.Service.Interface;
using ItemManagementSystem.Service.Dto;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Results;

namespace ItemManagementSystem.Tests
{
    [TestClass]
    public class ItemControllerApiTest
    {
        private Mock<IItemSqlService> _mockService;
        private ItemController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockService = new Mock<IItemSqlService>();
            _controller = new ItemController(_mockService.Object);
        }

        #region GET Methods

        [TestMethod]
        public void GetAll_ShouldReturnAllItems()
        {
            // Arrange
            var items = new List<ItemDto> { new ItemDto { Id = 1, Name = "Item1" } };
            _mockService.Setup(s => s.GetAll()).Returns(items);

            // Act
            var result = _controller.GetAll();

            // Assert
            Assert.AreEqual(1, ((List<ItemDto>)result).Count);
        }

        [TestMethod]
        public void GetById_ShouldReturnItem_WhenItemExists()
        {
            // Arrange
            var item = new ItemDto { Id = 1, Name = "Item1" };
            _mockService.Setup(s => s.GetById(1)).Returns(item);

            // Act
            var result = _controller.GetById(1) as OkNegotiatedContentResult<ItemDto>;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Content.Id);
        }

        [TestMethod]
        public void GetById_ShouldReturnNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            _mockService.Setup(s => s.GetById(2)).Returns((ItemDto)null);

            // Act
            var result = _controller.GetById(2);

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        #endregion

        #region POST Method

        [TestMethod]
        public void Create_ShouldReturnCreatedItem_WhenModelIsValid()
        {
            // Arrange
            var newItem = new ItemDto { Id = 1, Name = "NewItem" };
            _mockService.Setup(s => s.Add(newItem));

            // Act
            var result = _controller.Create(newItem) as OkNegotiatedContentResult<ItemDto>;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(newItem.Id, result.Content.Id);
            _mockService.Verify(s => s.Add(newItem), Times.Once);
        }

        [TestMethod]
        public void Create_ShouldReturnBadRequest_WhenModelIsInvalid()
        {
            // Arrange
            _controller.ModelState.AddModelError("Name", "Required");
            var newItem = new ItemDto();

            // Act
            var result = _controller.Create(newItem);

            // Assert
            Assert.IsInstanceOfType(result, typeof(InvalidModelStateResult));
        }

        #endregion

        #region PUT Method

        [TestMethod]
        public void Update_ShouldReturnUpdatedItem_WhenItemExists()
        {
            // Arrange
            var updatedItem = new ItemDto { Id = 1, Name = "Updated" };
            _mockService.Setup(s => s.Update(1, updatedItem)).Returns(true);

            // Act
            var result = _controller.Update(1, updatedItem) as OkNegotiatedContentResult<ItemDto>;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(updatedItem.Id, result.Content.Id);
        }

        [TestMethod]
        public void Update_ShouldReturnNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            var updatedItem = new ItemDto { Id = 2, Name = "Updated" };
            _mockService.Setup(s => s.Update(2, updatedItem)).Returns(false);

            // Act
            var result = _controller.Update(2, updatedItem);

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void Update_ShouldReturnBadRequest_WhenModelIsInvalid()
        {
            // Arrange
            _controller.ModelState.AddModelError("Name", "Required");
            var updatedItem = new ItemDto();

            // Act
            var result = _controller.Update(1, updatedItem);

            // Assert
            Assert.IsInstanceOfType(result, typeof(InvalidModelStateResult));
        }

        #endregion

        #region DELETE Method

        [TestMethod]
        public void Delete_ShouldReturnOk_WhenItemExists()
        {
            // Arrange
            _mockService.Setup(s => s.Delete(1)).Returns(true);

            // Act
            var result = _controller.Delete(1);

            // Assert
            Assert.IsInstanceOfType(result, typeof(OkResult));
        }

        [TestMethod]
        public void Delete_ShouldReturnNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            _mockService.Setup(s => s.Delete(2)).Returns(false);

            // Act
            var result = _controller.Delete(2);

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        #endregion
    }
}
