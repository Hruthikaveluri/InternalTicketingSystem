//using AutoMapper;
//using Castle.Core.Logging;
//using InternalTicketingSystem.Data;
//using InternalTicketingSystem.Models;
//using InternalTicketingSystem.Repositories;
//using InternalTicketingSystem.Services;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using Microsoft.Extensions.Logging;
//using System.Collections.Generic;
//using System.Linq;
//using InternalTicketingSystem.DTOs.Ticket;
//using InternalTicketingSystem.DTOs.User;

//namespace InternalTicketingSystem.Services.Tests
//{
//    [TestClass()]
//    public class TicketServiceTests
//    {
//        private Mock<IGenericRepository<Ticket>> _ticketRepoMock;
//        private Mock<IUserService> _userServiceMock;
//        private Mock<IMapper> _mapperMock;
//        private TicketService _ticketService;
//        private Mock<ILogger<TicketService>> _loggerMock;

//        [TestInitialize]
//        public void Setup()
//        {
//            _ticketRepoMock = new Mock<IGenericRepository<Ticket>>();
//            _userServiceMock = new Mock<IUserService>();
//            _mapperMock = new Mock<IMapper>();


//            _ticketService = new TicketService(
//            _ticketRepoMock.Object,
//            _mapperMock.Object,
//            _userServiceMock.Object,
//            _loggerMock.Object
//            );
//        }

//        [TestMethod()]
//        public void AddTicketTest()
//        {
//            var creator = new User { UserId = 1, Name = "John" };
//            var assignee = new User { UserId = 2, Name = "Alice" };

//            _userServiceMock.Setup(s => s.GetUserByName("John")).Returns(creator);
//            _userServiceMock.Setup(s => s.GetUserByName("Alice")).Returns(assignee);

//            var ticketDto = new TicketDTO
//            {
//                Title = "Bug",
//                Description = "Fix login bug",
//                Status = "Open",
//                Priority = "High",
//                CreatedDate = System.DateTime.Now,
//                Assignee = "Alice",
//                Creator = "John",
//                Category = "Bug",
//                TeamName = "Dev Team"
//            };

//            // Act
//            var result = _ticketService.AddTicket(ticketDto);

//            Assert.IsNotNull(result);
//            Assert.AreEqual("Ticket created successfully", result.Message);

//            //Assert.Fail();
//        }

//        [TestMethod()]
//        public void GetTicketByUserIDTest()
//        {
//            //Arrange
//            _userServiceMock.Setup(s => s.GetByUserID(1)).Returns(new UserDTO { Name = "John" });
//            _userServiceMock.Setup(s => s.GetByUserID(2)).Returns(new UserDTO { Name = "Alice" });
//            var tickets = new List<Ticket>
//                {
//                new Ticket
//                {
//                    TicketId = 1,
//                    Title = "Bug",
//                    Description = "Issue",
//                    CreatorId = 1,
//                    AssigneeId = 2,
//                    CreatedDate = System.DateTime.Now,
//                    Status = "Open",
//                    Priority = "Medium",
//                    Category = "Bug",
//                    TeamName = "Backend"
//                }
//            };

//            _ticketRepoMock.Setup(r => r.GetAllRecords()).Returns(tickets);


//            var result = _ticketService.GetTicketsByUserID(1);

//            Assert.AreEqual(1, result.Count);
//            Assert.AreEqual("Bug", result[0].Title);

//        }

//        [TestMethod()]
//        public void GetTicketByTicketIDTest()
//        {
//            _userServiceMock.Setup(s => s.GetByUserID(1)).Returns(new UserDTO { Name = "John" });
//            _userServiceMock.Setup(s => s.GetByUserID(2)).Returns(new UserDTO { Name = "Alice" });
//            var ticket = new Ticket
//            {
//                TicketId = 1,
//                Title = "Fix crash",
//                Description = "Crash on save",
//                CreatorId = 1,
//                AssigneeId = 2,
//                Creator = new User { Name = "John" },
//                Assignee = new User { Name = "Alice" },
//                CreatedDate = System.DateTime.Now,
//                Status = "In Progress",
//                Priority = "High",
//                Category = "Crash",
//                TeamName = "API Team"
//            };

//            _ticketRepoMock.Setup(r => r.GetRecordByID(1)).Returns(ticket);

//            var result = _ticketService.GetTicketByTicketID(1);

//            Assert.AreEqual("Fix crash", result.Title);

//        }

//        [TestMethod()]
//        public void UpdateTicketTest()
//        {

//            var dto = new TicketDTO
//            {
//                Title = "Fix typo",
//                Description = "Spelling error",
//                Status = "Resolved",
//                Priority = "Low",
//                CreatedDate = System.DateTime.Now,
//                Creator = "John",
//                Assignee = "Alice",
//                Category = "UI",
//                TeamName = "UX Team"
//            };

//            var ticket = new Ticket { TicketId = 2 };

//            _userServiceMock.Setup(s => s.GetUserByName("John")).Returns(new User { UserId = 1 });
//            _userServiceMock.Setup(s => s.GetUserByName("Alice")).Returns(new User { UserId = 2 });

//            _mapperMock.Setup(m => m.Map<Ticket>(dto)).Returns(ticket);
//            _mapperMock.Setup(m => m.Map<TicketDTO>(It.IsAny<Ticket>())).Returns(dto);

//            _ticketRepoMock.Setup(r => r.UpdateRecord(It.IsAny<Ticket>())).Returns(ticket);

//            var result = _ticketService.UpdateTicket(dto, 2);

//            Assert.IsNotNull(result);
//            Assert.AreEqual("Fix typo", result.Title);


//        }

//        [TestMethod()]
//        public void DeleteTicketTest()
//        {
//            _ticketRepoMock.Setup(r => r.DeleteRecord(1)).Returns(1);

//            var result = _ticketService.DeleteTicket(1);

//            Assert.AreEqual(1, result);
//        }
//    }
//}