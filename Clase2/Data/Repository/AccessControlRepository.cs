using NucleoAccess.Data.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace NucleoAccess.Data  // Ajustá el namespace si es necesario
{
    public class AccessControlRepository
    {
        /*private readonly NucleoAccessContext context;

        public AccessControlRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public async Task<(bool AccessGranted, string Message)> CheckAccessAsync(string rfidTag, int zoneId)
        {
            try
            {
                var user = await context.Users
                    .Where(u => u.RfidTag == rfidTag && u.IsActive)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    LogAccessAttemptAsync(null, zoneId, false, "RFID no encontrado o usuario inactivo.");
                    return (false, "RFID no encontrado o usuario inactivo.");
                }

                var hasAccess = await context.UsersZones
                    .Where(uza => uza.UserId == user.UserId && uza.ZoneId == zoneId
                        && (uza.AccessEndDate == null || uza.AccessEndDate >= DateTime.Today))
                    .AnyAsync();

                string message = hasAccess ? "Acceso autorizado." : "Acceso denegado: no autorizado para esta zona.";
                LogAccessAttemptAsync(user.UserId, zoneId, hasAccess, hasAccess ? null : message);

                return (hasAccess, message);
            }
            catch (Exception ex)
            {
                LogAccessAttemptAsync(null, zoneId, false, $"Error: {ex.Message}");
                return (false, $"Error al verificar acceso: {ex.Message}");
            }
        }

        /*private void LogAccessAttemptAsync(string userId, int zoneId, bool success, string errorMessage)
        {
            var log = new AccessLogRepository
            {
                UserId = userId,
                ZoneId = zoneId,
                Timestamp = DateTime.UtcNow,
                Success = success,
                ErrorMessage = errorMessage
            };
            context.AccessLogs.Add(log);
            context.SaveChangesAsync();
        }*/
    }
}
