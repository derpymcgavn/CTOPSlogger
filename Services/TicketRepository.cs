using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CTOPSlogger.Data;
using CTOPSlogger.Persistence;

namespace CTOPSlogger.Services
{
    public class TicketRepository
    {
        private readonly AppDbContext _db;
        public TicketRepository(AppDbContext db) { _db = db; }

        public Task<List<Ticket>> ListAsync(TicketStatus? status = null) =>
            _db.Tickets.AsNoTracking().Where(t => !status.HasValue || t.Status == status).OrderBy(t => t.CreatedAt).ToListAsync();

        public async Task<Ticket> CreateAsync(User actor, string decedentName, string caseNumber, string notes)
        {
            if (!Policies.Ticket_CanCreate(actor)) throw new InvalidOperationException("Not authorized");
            var nextNumber = (await _db.Tickets.MaxAsync(t => (int?)t.TicketNumber)) ?? 0; nextNumber++;
            var ticket = new Ticket { TicketNumber = nextNumber, CreatedByUserId = actor.Id, DecedentName = decedentName, CaseNumber = caseNumber, Notes = notes };
            await _db.Tickets.AddAsync(ticket);
            await _db.SaveChangesAsync();
            await AddEvent(ticket.Id, actor.Id, "Created", null);
            return ticket;
        }

        public async Task<bool> ClaimAsync(Guid id, User actor)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            var t = await _db.Tickets.SingleOrDefaultAsync(x => x.Id == id);
            if (t == null || !Policies.Ticket_CanClaim(actor, t)) return false;
            t.Status = TicketStatus.InProgress; t.ClaimedByUserId = actor.Id; t.ClaimedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await AddEvent(t.Id, actor.Id, "Claimed", null);
            await tx.CommitAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Ticket updated, User actor)
        {
            var t = await _db.Tickets.SingleOrDefaultAsync(x => x.Id == updated.Id);
            if (t == null || !Policies.Ticket_CanUpdate(actor, t)) return false;
            t.DecedentName = updated.DecedentName; t.CaseNumber = updated.CaseNumber; t.Notes = updated.Notes;
            await _db.SaveChangesAsync();
            await AddEvent(t.Id, actor.Id, "Updated", null);
            return true;
        }

        public async Task<bool> CompleteAsync(Guid id, User actor)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            var t = await _db.Tickets.SingleOrDefaultAsync(x => x.Id == id);
            if (t == null || !Policies.Ticket_CanComplete(actor, t)) return false;
            t.Status = TicketStatus.Completed; t.CompletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await AddEvent(t.Id, actor.Id, "Completed", null);
            await tx.CommitAsync();
            return true;
        }

        public async Task<bool> MarkPrintedAsync(Guid id, User actor)
        {
            if (!Policies.Ticket_CanPrint(actor)) return false;
            var t = await _db.Tickets.SingleOrDefaultAsync(x => x.Id == id);
            if (t == null || t.Status != TicketStatus.Completed) return false;
            t.Status = TicketStatus.Printed; t.PrintedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await AddEvent(t.Id, actor.Id, "Printed", null);
            return true;
        }

        public async Task<bool> ReopenAsync(Guid id, User actor, string reason)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            var t = await _db.Tickets.SingleOrDefaultAsync(x => x.Id == id);
            if (t == null || !Policies.Ticket_CanReopen(actor, t)) return false;
            t.Status = TicketStatus.InProgress; t.ClaimedByUserId = actor.Id; t.ClaimedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await AddEvent(t.Id, actor.Id, "Reopened", reason);
            await tx.CommitAsync();
            return true;
        }

        private async Task AddEvent(Guid ticketId, Guid actorId, string type, string desc)
        {
            await _db.TicketEvents.AddAsync(new TicketEvent { TicketId = ticketId, CreatedBy = actorId, EventType = type, Description = desc });
            await _db.SaveChangesAsync();
        }
    }
}
