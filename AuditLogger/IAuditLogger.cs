using System.Threading.Tasks;

namespace AuditLogger
{
    public interface IAuditLogger
    {
        Task LogAsync(AuditLogEntry entry);
    }
}
