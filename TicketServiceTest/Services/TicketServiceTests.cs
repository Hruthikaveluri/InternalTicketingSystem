using AutoMapper;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.DTOs.Team;
using InternalTicketingSystem.DTOs.Ticket;
using InternalTicketingSystem.DTOs.User;
using InternalTicketingSystem.Exceptions;
using InternalTicketingSystem.Mappers;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Repositories;
using InternalTicketingSystem.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InternalTicketingSystem.Services.Tests
{
    [TestClass]
    public class TicketServiceTests
    {
        private Mock<IGenericRepository<Ticket>> _ticketRepoMock;
        private Mock<IUserService> _userServiceMock;
        private Mock<ITeamService> _teamServiceMock;
        private Mock<ILogger<TicketService>> _loggerMock;
        private Mock<IMapper> _mapperMock;
        private TicketService _ticketService;

        [TestInitialize]
        public void Setup()
        {
            _ticketRepoMock = new Mock<IGenericRepository<Ticket>>();
            _userServiceMock = new Mock<IUserService>();
            _teamServiceMock = new Mock<ITeamService>();
            _loggerMock = new Mock<ILogger<TicketService>>(); // ✅ Added logger mock
            _mapperMock = new Mock<IMapper>();



            // ✅ Now pass all required dependencies to the TicketService constructor
            _ticketService = new TicketService(
                _ticketRepoMock.Object,
                _mapperMock.Object,
                _userServiceMock.Object,
                _teamServiceMock.Object,
                _loggerMock.Object
            );
        }

        public void AddTicketTest()
        {
            // Arrange
            var ticketDto = new TicketDTO
            {
                Title = "Sample Ticket",
                Description = "This is a sample description.",
                Creator = "creatorUser",
                Assignee = "assigneeUser",
                TeamName = "Development",
                Priority = "High",
                Category = "Bug",
                Status = "Open",
                CreatedDate = DateTime.Parse("2025-08-10")
            };

            var creatorUser = new User { UserId = 1, Name = "creatorUser" };
            var assigneeUser = new User { UserId = 2, Name = "assigneeUser" };

            var teamEntity = new Teams { TeamId = 1, TeamName = "Development" };
            var teamDTO = new TeamDTO { TeamId = 1, TeamName = "Development" };

            var mappedTicket = new Ticket
            {
                TicketId = 100,
                Title = ticketDto.Title,
                Description = ticketDto.Description,
                TeamName = ticketDto.TeamName,
                Priority = ticketDto.Priority,
                Category = ticketDto.Category,
                Status = ticketDto.Status,
                CreatedDate = ticketDto.CreatedDate,
                CreatorId = creatorUser.UserId,
                AssigneeId = assigneeUser.UserId
            };

            // Setup user service
            _userServiceMock.Setup(x => x.GetUserByName("creatorUser")).Returns(creatorUser);
            _userServiceMock.Setup(x => x.GetUserByName("assigneeUser")).Returns(assigneeUser);

            // Setup team entity return
            var teamList = new List<Teams> { teamEntity };

            // Setup mapper to map Teams -> TeamDTO
            _mapperMock.Setup(m => m.Map<List<TeamDTO>>(teamList)).Returns(new List<TeamDTO> { teamDTO });

            // Setup teamService to return TeamDTO list
            _teamServiceMock.Setup(x => x.GetAllTeams()).Returns(new List<TeamDTO> { teamDTO });

            // Setup ticket mapping and repository
            _ticketRepoMock.Setup(x => x.GetAllRecords()).Returns(new List<Ticket>());
            _mapperMock.Setup(m => m.Map<Ticket>(ticketDto)).Returns(mappedTicket);
            _ticketRepoMock.Setup(t => t.AddRecord(It.IsAny<Ticket>())).Returns(mappedTicket);

            // Act
            var response = _ticketService.AddTicket(ticketDto);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual("Ticket created successfully", response.Message);
            Assert.AreEqual(100, response.TicketId);
        }


        [TestMethod]
        public void DeleteTicketTest()
        {
            var ticket = new Ticket { TicketId = 5 };
            _ticketRepoMock.Setup(r => r.GetRecordByID(5)).Returns(ticket);
            _ticketRepoMock.Setup(r => r.DeleteRecord(5)).Returns(5);

            var result = _ticketService.DeleteTicket(5);

            Assert.AreEqual(5, result);
        }

        //[TestMethod]
        //[ExpectedException(typeof(EntityNotFoundException))]
        //public void DeleteTicket_Invalid_Throws()
        //{
        //    _ticketRepoMock.Setup(r => r.GetRecordByID(99)).Returns((Ticket)null);
        //    _ticketService.DeleteTicket(99);
        //}

        [TestMethod]
        public void GetUserTicketOverviewTest()
        {
            var tickets = new List<Ticket>
            {
                new Ticket { Status = "Open", CreatedDate = DateTime.Today, AssigneeId = 1, Priority = "High", Category = "Bug", CreatorId = 1 },
                new Ticket { Status = "Closed", CreatedDate = DateTime.Today.AddDays(-1), AssigneeId = 2, Priority = "Low", Category = "Task", CreatorId = 1 },
                new Ticket { Status = "On Hold", CreatedDate = DateTime.Today.AddDays(-3), AssigneeId = 0, Priority = "High", Category = "Feature", CreatorId = 1 }
            };

            _ticketRepoMock.Setup(r => r.GetAllRecords()).Returns(tickets);

            var result = _ticketService.GetUserTicketOverview(1);

            Assert.AreEqual(3, result.AllTickets);
            Assert.AreEqual(1, result.OpenTickets);
            Assert.AreEqual(1, result.TicketsDueToday);
        }

        [TestMethod]
        public void GetTicketByTicketIDTest()
        {
            // Arrange
            int ticketId = 1;

            var ticket = new Ticket
            {
                TicketId = ticketId,
                Title = "Login Issue",
                Description = "Cannot log into the system",
                CreatorId = 101,
                AssigneeId = 102,
                Status = "Open",
                Priority = "High",
                CreatedDate = DateTime.Now,
                Category = "Bug",
                TeamName = "Dev Team"
            };

            var creatorUserDto = new UserDTO
            {
                Name = "Hruthika",
                Email = "hruthika@example.com"
            };

            var assigneeUserDto = new UserDTO
            {
                Name = "Charan",
                Email = "charan@example.com"
            };

            var mappedDto = new TicketDTO
            {
                TicketId = ticket.TicketId,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedDate = ticket.CreatedDate,
                Category = ticket.Category,
                TeamName = ticket.TeamName
                // Creator and Assignee will be set after mapping
            };

            _ticketRepoMock.Setup(r => r.GetRecordByID(ticketId)).Returns(ticket);
            _userServiceMock.Setup(s => s.GetByUserID(101)).Returns(creatorUserDto);
            _userServiceMock.Setup(s => s.GetByUserID(102)).Returns(assigneeUserDto);
            _mapperMock.Setup(m => m.Map<TicketDTO>(ticket)).Returns(mappedDto);

            // Act
            var response = _ticketService.GetTicketByTicketID(ticketId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(ticket.TicketId, response.TicketId);
            Assert.AreEqual("Hruthika", response.Creator);
            
        }

    }
}
