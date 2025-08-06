namespace InternalTicketingSystem.DTOs.Ticket
{
    public class TicketDashboardDTO
    {
        public int OverdueTasks { get; set; }
        public int TicketsDueToday { get; set; }
        public int OpenTickets { get; set; }
        public int TicketsOnHold { get; set; }
        public int UnassignedTickets { get; set; }
        public int AllTickets { get; set; }

        public Dictionary<string, int> PriorityBreakdown { get; set; }
        public Dictionary<string, int> StatusBreakdown { get; set; }
        public Dictionary<string, int> CategoryBreakdown { get; set; }
    }
}
