using CTOPSlogger.Data;

namespace CTOPSlogger.Services
{
    public static class Policies
    {
        public static bool Ticket_CanCreate(User u) => u.Role is UserRole.Transport or UserRole.Crematory or UserRole.Admin;
        public static bool Ticket_CanClaim(User u, Ticket t) => (u.Role is UserRole.Crematory or UserRole.Admin) && t.Status == TicketStatus.New;
        public static bool Ticket_CanUpdate(User u, Ticket t) => u.Role is UserRole.Crematory or UserRole.Admin && t.Status == TicketStatus.InProgress && (t.ClaimedByUserId == u.Id || u.Role == UserRole.Admin);
        public static bool Ticket_CanComplete(User u, Ticket t) => u.Role is UserRole.Crematory or UserRole.Admin && t.Status == TicketStatus.InProgress && (t.ClaimedByUserId == u.Id || u.Role == UserRole.Admin);
        public static bool Ticket_CanPrint(User u) => u.Role == UserRole.Admin;
        public static bool Ticket_CanReopen(User u, Ticket t) => u.Role == UserRole.Admin && t.Status == TicketStatus.Printed;
        public static bool Ops_CanCreate(User u) => u.Role is UserRole.Transport or UserRole.Crematory or UserRole.Admin;
        public static bool Ops_CanUpdate(User u, OpsLog log) => u.Role is UserRole.Crematory or UserRole.Admin && log.Status == OpsLogStatus.Open;
        public static bool Ops_CanClose(User u) => u.Role is UserRole.Crematory or UserRole.Admin;
        public static bool Ops_CanExport(User u) => u.Role == UserRole.Admin;
    }
}
