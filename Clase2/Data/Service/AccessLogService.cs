using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Service
{
    public class AccessLogService
    {
        private readonly AccessLogRepository accessLogRepository;
        private readonly UserRepository userRepository;
        private readonly ZoneRepository zoneRepository;

        public AccessLogService(AccessLogRepository _accessLogRepository, UserRepository _userRepository, ZoneRepository _zoneRepository)
        {
            accessLogRepository = _accessLogRepository;
            userRepository = _userRepository;
            zoneRepository = _zoneRepository;
        }

        public void CreateAccessLog(AccessLogs accessLog)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(accessLog.UserId))
                    throw new Exception("El ID del usuario es obligatorio.");
                if (userRepository.GetById(accessLog.UserId) == null)
                    throw new Exception("El usuario no existe.");
                if (zoneRepository.GetById(accessLog.ZoneId) == null)
                    throw new Exception("La zona no existe.");
                if (accessLog.Timestamp == default(DateTime))
                    throw new Exception("La fecha y hora son obligatorias.");

                accessLogRepository.Add(accessLog);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear registro de acceso: " + ex.Message);
            }
        }

        public void UpdateAccessLog(AccessLogs accessLog)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(accessLog.UserId))
                    throw new Exception("El ID del usuario es obligatorio.");
                if (userRepository.GetById(accessLog.UserId) == null)
                    throw new Exception("El usuario no existe.");
                if (zoneRepository.GetById(accessLog.ZoneId) == null)
                    throw new Exception("La zona no existe.");
                if (accessLog.Timestamp == default(DateTime))
                    throw new Exception("La fecha y hora son obligatorias.");

                accessLogRepository.Update(accessLog);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar registro de acceso: " + ex.Message);
            }
        }

        public void DeleteAccessLog(int logId)
        {
            try
            {
                if (accessLogRepository.GetById(logId) == null)
                    throw new Exception("Registro de acceso no encontrado.");

                accessLogRepository.Delete(logId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar registro de acceso: " + ex.Message);
            }
        }

        public List<AccessLogs> GetAllAccessLogs()
        {
            try
            {
                return accessLogRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener registros de acceso: " + ex.Message);
            }
        }

        public List<AccessLogs> GetAccessLogsByUserId(string userId)
        {
            try
            {
                if (userRepository.GetById(userId) == null)
                    throw new Exception("El usuario no existe.");

                return accessLogRepository.GetByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener registros de acceso por usuario: " + ex.Message);
            }
        }

        public bool ValidateAccessSequence(string userId, int zoneId)
        {
            using (var context = new NucleoAccessContext())
            {
                // 1. Ver si el usuario YA ESTÁ en alguna zona
                var currentZone = context.AccessLogs
                    .Where(a => a.UserId == userId && a.Success == true)
                    .OrderByDescending(a => a.Timestamp)
                    .Select(a => a.ZoneId)
                    .FirstOrDefault();

                if (currentZone != null)
                {
                    // 2. Ver si puede ir de currentLocation.ZoneId → zoneId
                    bool isAllowed = context.ZoneSequences
                        .Any(zs => zs.FromZoneId == currentZone && zs.ToZoneId == zoneId);

                    return isAllowed;
                }

                // Primera entrada: solo permitir a la zona de entrada principal (ZoneId = 1) 
                return zoneId == 1;
            }
        }
    }
}
