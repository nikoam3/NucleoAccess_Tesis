using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Repository
{
    public class UserZoneAccessRepository
    {
        private readonly NucleoAccessContext context;

        public UserZoneAccessRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<UsersZonesAccess> GetAll()
        {
            try
            {
                return context.UsersZonesAccess
                    .OrderBy(uza => uza.AccessStartDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos de usuario a zonas: " + ex.Message);
            }
        }

        public UsersZonesAccess GetById(string userId, int zoneId)
        {
            try
            {
                return context.UsersZonesAccess
                    .FirstOrDefault(uza => uza.UserId == userId && uza.ZoneId == zoneId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener acceso de usuario a zona por ID: " + ex.Message);
            }
        }

        public List<UsersZonesAccess> GetByUserId(string userId)
        {
            try
            {
                return context.UsersZonesAccess
                    .Where(uza => uza.UserId == userId)
                    .OrderBy(uza => uza.AccessStartDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos por usuario: " + ex.Message);
            }
        }

        public void Add(UsersZonesAccess UsersZonesAccess)
        {
            try
            {
                context.UsersZonesAccess.Add(UsersZonesAccess);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar acceso de usuario a zona: " + ex.Message);
            }
        }

        public void Update(UsersZonesAccess UsersZonesAccess)
        {
            try
            {
                var existingAccess = context.UsersZonesAccess
                    .FirstOrDefault(uza => uza.UserId == UsersZonesAccess.UserId && uza.ZoneId == UsersZonesAccess.ZoneId) ?? throw new Exception("Acceso de usuario a zona no encontrado.");

                existingAccess.AccessStartDate = UsersZonesAccess.AccessStartDate;
                existingAccess.AccessEndDate = UsersZonesAccess.AccessEndDate;

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar acceso de usuario a zona: " + ex.Message);
            }
        }

        public void Delete(string userId, int zoneId)
        {
            try
            {
                var UsersZonesAccess = context.UsersZonesAccess
                    .FirstOrDefault(uza => uza.UserId == userId && uza.ZoneId == zoneId) ?? throw new Exception("Acceso de usuario a zona no encontrado.");

                context.UsersZonesAccess.Remove(UsersZonesAccess);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar acceso de usuario a zona: " + ex.Message);
            }
        }
    }
}
