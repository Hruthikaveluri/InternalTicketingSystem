using InternalTicketingSystem.Controllers;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.DTOs.Ticket;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Text.Json;

namespace InternalTicketingSystem.Controllers.Tests
{
    [TestClass()]
    public class TicketControllerTests
    {
        private Mock<ITicketService> _mockTicketService;
        private Mock<ILogger<TicketController>> _mockLogger;
        private TicketController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockTicketService = new Mock<ITicketService>();
            _mockLogger = new Mock<ILogger<TicketController>>();
            _controller = new TicketController(_mockTicketService.Object, _mockLogger.Object);
        }

        [TestMethod()]
        public void CreateTicketTest()
        {
            var ticketDto = new TicketDTO
            {
                TicketId = 10,
                Title = "New Feature",
                Description = "Add dark mode",
                Status = "Open",
                Priority = "Medium",
                Category = "Feature",
                TeamName = "Frontend",
                Creator = "John",
                Assignee = "Doe",
                CreatedDate = DateTime.Now
            };

            var res = new TicketCreateResponseDTO
            {
                TicketId = 10,
                Message = "Ticket created successfully"
            };

            _mockTicketService.Setup(t => t.AddTicket(ticketDto)).Returns(res);

            // Act
            var result = _controller.CreateTicket(ticketDto);

            var okResult = result.Result as OkObjectResult;
           // Assert.IsNotNull(okResult);

            // dynamic or strongly typed object
            dynamic response = okResult.Value;

            Assert.AreEqual("Ticket created successfully", response.Message);
        }

        [TestMethod()]
        public void CreateTicketTestFailed()
        {
            var ticketDto = new TicketDTO
            {
                TicketId = 10,
                Title = "New Feature",
                Description = "Add dark mode",
                Status = "Open",
                Priority = "Medium",
                Category = "Feature",
                TeamName = "Frontend",
                Creator = "John",
                Assignee = "",
                CreatedDate = DateTime.Now
            };

            var res = new TicketCreateResponseDTO
            {
                TicketId = 10,
                Message = "Ticket created successfully"
            };

            _mockTicketService.Setup(t => t.AddTicket(ticketDto)).Throws(new Exception("Creator user not found")); ;

            // Act
            var result = _controller.CreateTicket(ticketDto);

            var okResult = result.Result as OkObjectResult;
            Assert.IsNull(okResult);
        }

        [TestMethod()]
        public void GetTicketByIDTest()
        {
            //Arrange
            int ticketId = 10;
            var ticketDto = new TicketDTO
            {
                TicketId = ticketId,
                Title = "Test Ticket",
                Description = "Testing ticket retrieval",
                Status = "Open",
                Priority = "High",
                Category = "Bug",
                TeamName = "QA",
                Creator = "Alice",
                Assignee = "Bob",
                CreatedDate = DateTime.Now
            };

            _mockTicketService.Setup(t => t.GetTicketByTicketID(ticketId)).Returns(ticketDto);
            //Act
            var result = _controller.GetTicketByID(ticketId);
            Console.WriteLine(result);
            //Assert
            Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
            var okResult = result.Result as OkObjectResult;
            var response = okResult.Value;
            Console.WriteLine(JsonSerializer.Serialize(response));
            Assert.AreEqual(ticketDto, response);
        }

        [TestMethod]
        public void GetTicketByIDTestFailed()
        {
            // Arrange
            int TicketId = 999;

            // Mock the service to return null when an invalid ID is passed
            _mockTicketService.Setup(t => t.GetTicketByTicketID(TicketId)).Returns((TicketDTO)null);

            // Act
            var result = _controller.GetTicketByID(TicketId);

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult)); // Should return 404
        }


        [TestMethod()]
        public void GetAllTicketsTest()
        {
            var userId = 1;
            var mockTickets = new List<TicketDTO>
        {
        new TicketDTO
        {
            TicketId = 1,
            Title = "Bug",
            Description = "Fix login issue",
            Status = "Open",
            Priority = "High",
            CreatedDate = DateTime.Now,
            Creator = "John",
            Assignee = "Alice",
            Category = "Bug",
            TeamName = "Backend"
        },
        new TicketDTO
        {
            TicketId = 2,
            Title = "Feature Request",
            Description = "Add export feature",
            Status = "Open",
            Priority = "Medium",
            CreatedDate = DateTime.Now,
            Creator = "John",
            Assignee = "Bob",
            Category = "Feature",
            TeamName = "Frontend"
        }
        };
            _mockTicketService.Setup(s => s.GetTicketsByUserID(userId)).Returns(mockTickets);
            //Act
            var result = _controller.GetAllTickets(userId);
            var Okres = result.Result as OkObjectResult;
            var resVal = Okres.Value as List<TicketDTO>;


            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
            Assert.AreEqual(resVal[0].Creator, "John");
            //Assert.IsInstanceOfType(resVal, typeof(List<TicketDTO>));

        }

        [TestMethod]
        public void GetAllTicketsTestFailed()
        {
            // Arrange
            int invalidUserId = 999;
            var expectedMessage = $"User not found:{invalidUserId}";

            _mockTicketService
                .Setup(service => service.GetTicketsByUserID(invalidUserId))
                .Throws(new KeyNotFoundException(expectedMessage));

            // Act
            var result = _controller.GetAllTickets(invalidUserId);
            var notFoundResult = result.Result as NotFoundObjectResult;

            // Assert
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);

            var response = notFoundResult.Value as ErrorResponseDTO;
            Assert.IsNotNull(response);
            Assert.AreEqual(expectedMessage, response.Message);
        }




        [TestMethod()]
        public void UpdateTicketTest()
        {
            var ticketId = 10;
            var ticketDto = new TicketDTO
            {
                TicketId = ticketId,
                Title = "Updated Feature",
                Description = "Dark mode updated",
                Status = "In Progress",
                Priority = "High",
                Category = "Feature",
                TeamName = "Frontend",
                Creator = "John",
                Assignee = "Doe",
                CreatedDate = DateTime.Now
            };

            _mockTicketService.Setup(t => t.UpdateTicket(ticketDto, ticketId)).Returns(ticketDto);
            //Act
            var result = _controller.UpdateTicket(ticketDto, ticketId);

            var okResult = result.Result as OkObjectResult;
            var response = okResult.Value as TicketDTO;

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
            Assert.IsNotNull(response);
            Assert.AreEqual(ticketDto.TicketId, response.TicketId);
            

        }

        [TestMethod()]
        public void DeleteTicketTest()
        {
            //Arrange
            var ticketId = 10;
            //var message = "Ticket Deleted";
            _mockTicketService.Setup(t=>t.DeleteTicket(ticketId));

            //Act
            var result = _controller.DeleteTicketById(ticketId);
            Console.WriteLine(result);

            //Assert
            //Assert.AreEqual("Ticket Deleted",result);
        }
    }
}