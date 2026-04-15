using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;

namespace NucleoAccess.Data.Service
{
    public class UserZoneAccessService
    {
        private readonly UserZoneAccessRepository userZoneAccessRepository;
        private readonly UserRepository userRepository;
        private readonly ZoneRepository zoneRepository;

        public UserZoneAccessService(UserZoneAccessRepository usersZonesAccessRepository, UserRepository usersRepository, ZoneRepository zonesRepository)
        {
            userZoneAccessRepository = usersZonesAccessRepository;
            userRepository = usersRepository;
            zoneRepository = zonesRepository;
        }

        public void CreateUserZoneAccess(UsersZonesAccess userZoneAccess)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(userZoneAccess.UserId))
                    throw new Exception("El ID del usuario es obligatorio.");
                if (userRepository.GetById(userZoneAccess.UserId) == null)
                    throw new Exception("El usuario no existe.");
                if (zoneRepository.GetById(userZoneAccess.ZoneId) == null)
                    throw new Exception("La zona no existe.");
                if (userZoneAccess.AccessStartDate == default(DateTime))
                    throw new Exception("La fecha de inicio es obligatoria.");
                if (userZoneAccess.AccessEndDate.HasValue && userZoneAccess.AccessEndDate <= userZoneAccess.AccessStartDate)
                    throw new Exception("La fecha de fin debe ser posterior a la de inicio.");
                if (userZoneAccessRepository.GetById(userZoneAccess.UserId, userZoneAccess.ZoneId) != null)
                    throw new Exception("El usuario ya tiene acceso asignado a esta zona.");

                userZoneAccessRepository.Add(userZoneAccess);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear acceso de usuario a zona: " + ex.Message);
            }
        }

        public void UpdateUserZoneAccess(UsersZonesAccess userZoneAccess)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(userZoneAccess.UserId))
                    throw new Exception("El ID del usuario es obligatorio.");
                if (userRepository.GetById(userZoneAccess.UserId) == null)
                    throw new Exception("El usuario no existe.");
                if (zoneRepository.GetById(userZoneAccess.ZoneId) == null)
                    throw new Exception("La zona no existe.");
                if (userZoneAccess.AccessStartDate == default(DateTime))
                    throw new Exception("La fecha de inicio es obligatoria.");
                if (userZoneAccess.AccessEndDate.HasValue && userZoneAccess.AccessEndDate <= userZoneAccess.AccessStartDate)
                    throw new Exception("La fecha de fin debe ser posterior a la de inicio.");

                userZoneAccessRepository.Update(userZoneAccess);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar acceso de usuario a zona: " + ex.Message);
            }
        }

        public void DeleteUserZoneAccess(string userId, int zoneId)
        {
            try
            {
                if (userZoneAccessRepository.GetById(userId, zoneId) == null)
                    throw new Exception("Acceso de usuario a zona no encontrado.");

                userZoneAccessRepository.Delete(userId, zoneId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar acceso de usuario a zona: " + ex.Message);
            }
        }

        public List<UsersZonesAccess> GetAllUserZoneAccess()
        {
            try
            {
                return userZoneAccessRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos de usuario a zonas: " + ex.Message);
            }
        }

        public List<UsersZonesAccess> GetUserZoneAccessByUserId(string userId)
        {
            try
            {
                if (userRepository.GetById(userId) == null)
                    throw new Exception("El usuario no existe.");

                return userZoneAccessRepository.GetByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener accesos por usuario: " + ex.Message);
            }
        }
    }
}