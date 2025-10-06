using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CTOPSlogger.Data;
using CTOPSlogger.Persistence;

namespace CTOPSlogger.Services
{
    public class OpsLogRepository
    {
        private readonly AppDbContext _db;
        public OpsLogRepository(AppDbContext db) { _db = db; }

        public Task<List<OpsLog>> ListAsync(OpsLogStatus? status = null) =>
            _db.OpsLogs.AsNoTracking().Where(o => !status.HasValue || o.Status == status).OrderByDescending(o => o.CreatedAt).ToListAsync();

        public async Task<OpsLog> CreateAsync(User actor, string unit, string shift, string body, Guid? ticketId = null)
        {
            if (!Policies.Ops_CanCreate(actor)) throw new InvalidOperationException("Not authorized");
            var log = new OpsLog { CreatedByUserId = actor.Id, Unit = unit, Shift = shift, Body = body, RelatedTicketId = ticketId };
            await _db.OpsLogs.AddAsync(log); await _db.SaveChangesAsync(); return log;
        }

        public async Task<bool> UpdateAsync(OpsLog updated, User actor)
        {
            var log = await _db.OpsLogs.SingleOrDefaultAsync(x => x.Id == updated.Id);
            if (log == null || !Policies.Ops_CanUpdate(actor, log)) return false;
            log.Unit = updated.Unit; log.Shift = updated.Shift; log.Body = updated.Body; log.RelatedTicketId = updated.RelatedTicketId;
            await _db.SaveChangesAsync(); return true;
        }

        public async Task<bool> CloseAsync(Guid id, User actor)
        {
            var log = await _db.OpsLogs.SingleOrDefaultAsync(x => x.Id == id);
            if (log == null || !Policies.Ops_CanClose(actor)) return false;
            log.Status = OpsLogStatus.Closed; log.ClosedAt = DateTime.UtcNow; await _db.SaveChangesAsync(); return true;
        }
    }
}
