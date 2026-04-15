using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity.Infrastructure;

namespace NucleoAccess.Data.Repository
{
    public class AccessLogRepository
    {
        private readonly NucleoAccessContext context;

        public AccessLogRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<AccessLogs> GetAll()
        {
            try
            {
                return context.AccessLogs.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener registros de acceso: " + ex.Message);
            }
        }

        public AccessLogs GetById(int logId)
        {
            try
            {
                return context.AccessLogs.Find(logId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener registro de acceso por ID: " + ex.Message);
            }
        }

        public List<AccessLogs> GetByUserId(string userId)
        {
            try
            {
                return context.AccessLogs
                    .Where(l => l.UserId == userId)
                    .OrderBy(l => l.Timestamp)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener registros de acceso por usuario: " + ex.Message);
            }
        }

        public void Add(AccessLogs accessLog)
        {
            try
            {
                context.AccessLogs.Add(accessLog);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar registro de acceso: " + ex.Message);
            }
        }

        public void Update(AccessLogs accessLog)
        {
            try
            {
                var existingLog = context.AccessLogs.Find(accessLog.LogId) ?? throw new Exception("Registro de acceso no encontrado.");

                existingLog.UserId = accessLog.UserId;
                existingLog.ZoneId = accessLog.ZoneId;
                existingLog.Timestamp = accessLog.Timestamp;
                existingLog.Success = accessLog.Success;
                existingLog.ErrorMessage = accessLog.ErrorMessage;

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar registro de acceso: " + ex.Message);
            }
        }

        public void Delete(int logId)
        {
            try
            {
                var accessLog = context.AccessLogs.Find(logId) ?? throw new Exception("Registro de acceso no encontrado.");

                context.AccessLogs.Remove(accessLog);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar registro de acceso: " + ex.Message);
            }
        }
    }
}