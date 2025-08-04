using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.DTOs.Ticket;


namespace InternalTicketingSystem.Services
{
    public interface ITicketService
    {
        public TicketCreateResponseDTO AddTicket(TicketDTO ticket);

        public List<TicketDTO> GetTicketsByUserID(int ID);

        public TicketDTO GetTicketByTicketID(int ID);

        public TicketDTO UpdateTicket(TicketDTO ticket,int id);

        public int DeleteTicket(int ID);

        public TicketDashboardDTO GetUserTicketOverview(int userId);
    }
}
