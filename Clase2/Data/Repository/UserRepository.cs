using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Repository
{
    public class UserRepository
    {
        private readonly NucleoAccessContext context;

        public UserRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<Users> GetAll()
        {
            try
            {
                return context.Users
                    .OrderBy(u => u.UserId)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuarios: " + ex.Message);
            }
        }

        public List<Users> GetAllEmployees()
        {
            try
            {
                return context.Users
                    .OrderBy(u => u.UserId)
                    .Where(u => u.Role == "Empleado")
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleados: " + ex.Message);
            }
        }

        public List<KeyValuePair<string, string>> GetEmployeesForComboBox()
        {
            try
            {
                return context.Users
                    .OrderBy(u => u.LastName)
                    .Select(u => new KeyValuePair<string, string>(u.UserId, $"{u.FirstName} {u.LastName}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleados para ComboBox: " + ex.Message);
            }
        }

        public Users GetById(string userId)
        {
            try
            {
                return context.Users.Find(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuario por ID: " + ex.Message);
            }
        }

        public Users GetByRfid(string cardRfidId)
        {
            try
            {
                return context.Users
                    .FirstOrDefault(u => u.CardRfidId == cardRfidId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuario por RFID: " + ex.Message);
            }
        }

        public void Add(Users user)
        {
            try
            {
                Models.Users usersRepository = context.Users.Add(user);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar usuario: " + ex.Message);
            }
        }

        public void Update(Users user)
        {
            try
            {
                var existingUser = context.Users.Find(user.UserId) ?? throw new Exception("Usuario no encontrado.");

                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;
                existingUser.Role = user.Role;
                existingUser.CardRfidId = user.CardRfidId;
                existingUser.IsActive = user.IsActive;

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar usuario: " + ex.Message);
            }
        }

        public void Delete(string userId)
        {
            try
            {
                var user = context.Users.Find(userId) ?? throw new Exception("Usuario no encontrado.");
                context.Users.Remove(user);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar usuario: " + ex.Message);
            }
        }
    }
}