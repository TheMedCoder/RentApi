using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RentARideDomain.Common;
using RentARideDomain.Entities;
using RentARideApplication.Common.Interfaces;
using System.Text.Json;

namespace RentARideInfrastructure.Interceptors
{
    public class AuditLogInterceptor : SaveChangesInterceptor
    {
        private readonly ICurrentUserService _currentUserService;

        public AuditLogInterceptor(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null) return await base.SavingChangesAsync(eventData, result, cancellationToken);

            var now = DateTime.UtcNow;
           
            // Handle Soft Delete
            foreach (var entry in context.ChangeTracker.Entries<ISoftDeletable>())
            {
                if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedOnUtc = now;
                }
            }

            // Handle Auditable Timestamps
            foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOnUtc = now;
                }
                else if (entry.State == EntityState.Modified || entry.Entity is ISoftDeletable { IsDeleted: true })
                {
                    entry.Entity.ModifiedOnUtc = now;
                }
            }

            // Handle Audit Logging (Snapshot changes)
            var auditEntries = context.ChangeTracker.Entries<IAuditable>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
                .ToList();

            if (auditEntries.Any())
            {
                var userId = _currentUserService.UserId;

                foreach (var entry in auditEntries)
                {
                    var auditLog = new AuditLog
                    {
                        EntityName = entry.Entity.GetType().Name,
                        EntityId = GetPrimaryKey(entry),
                        Action = entry.State.ToString(),
                        Timestamp = now,
                        UserId = userId,
                        Changes = SerializeChanges(entry)
                    };
                    
                    context.Add(auditLog);
                }
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private string GetPrimaryKey(EntityEntry entry)
        {
            var key = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
            // If Added, ID might be temporary or 0
            return key?.CurrentValue?.ToString() ?? "N/A";
        }

        private string SerializeChanges(EntityEntry entry)
        {
            var changes = new Dictionary<string, object?>();
            foreach(var prop in entry.Properties)
            {
                if (prop.IsModified || entry.State == EntityState.Added)
                {
                   changes[prop.Metadata.Name] = prop.CurrentValue;
                }
            }
            return JsonSerializer.Serialize(changes);
        }
    }
}
