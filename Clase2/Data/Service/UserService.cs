using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Service
{
    public class UserService
    {
        private readonly UserRepository userRepository;
        private readonly CardRfidRepository cardRfidRepository;

        public UserService(UserRepository usersRepository, CardRfidRepository cardRfidRepository)
        {
            this.userRepository = usersRepository;
            this.cardRfidRepository = cardRfidRepository;
        }

        public string GenerateUserId(string userType)
        {
            try
            {
                var prefix = "";
                switch (userType)
                {
                    case "Empleado":
                        prefix = "E";
                        break;
                    case "Visita":
                        prefix = "V";
                        break;
                    case "Contratista":
                        prefix = "C";
                        break;
                }

                var lastUser = userRepository.GetAll()
                    .Where(u => u.UserId.StartsWith(prefix))
                    .OrderByDescending(u => u.UserId)
                    .FirstOrDefault();

                int nextNumber = 1;
                if (lastUser != null)
                {
                    string numberPart = lastUser.UserId.Substring(prefix.Length);
                    if (int.TryParse(numberPart, out int number))
                        nextNumber = number + 1;
                }

                return $"{prefix}{nextNumber:D3}"; // Ej: E001, V001, C001
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar UserId: " + ex.Message);
            }
        }
        public void CreateUsers(Users user)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(user.FirstName))
                    throw new ArgumentException("El nombre es obligatorio.");
                if (user.FirstName.Length > 50)
                    throw new ArgumentException("El nombre no puede exceder los 50 caracteres.");
                if (string.IsNullOrWhiteSpace(user.LastName))
                    throw new ArgumentException("El apellido es obligatorio.");
                if (user.LastName.Length > 50)
                    throw new ArgumentException("El apellido no puede exceder los 50 caracteres.");
                if (string.IsNullOrWhiteSpace(user.Role))
                    throw new ArgumentException("El tipo de usuario es obligatorio.");
                if (!new[] { "Empleado", "Visita", "Contratista" }.Contains(user.Role))
                    throw new ArgumentException("Tipo de usuario inválido.");
                if (string.IsNullOrWhiteSpace(user.CardRfidId))
                    throw new ArgumentException("El RFID ID es obligatorio.");
                if (cardRfidRepository.GetById(user.CardRfidId).InUse == true)
                    throw new ArgumentException("El RFID ID ya está asignado a otro usuario.");

                var userReady = new Users
                {
                    UserId = GenerateUserId(user.Role.ToString()),
                    FirstName = user.FirstName.Trim(),
                    LastName = user.LastName.Trim(),
                    Role = user.Role,
                    IsActive = true, // Por defecto
                    CardRfidId = user.CardRfidId.Trim()
                };

                userRepository.Add(userReady);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear empleado: " + ex.Message);
            }
        }

        public void UpdateUsers(Users user)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(user.FirstName))
                    throw new ArgumentException("El nombre es obligatorio.");
                if (user.FirstName.Length > 50)
                    throw new ArgumentException("El nombre no puede exceder los 50 caracteres.");
                if (string.IsNullOrWhiteSpace(user.LastName))
                    throw new ArgumentException("El apellido es obligatorio.");
                if (user.LastName.Length > 50)
                    throw new ArgumentException("El apellido no puede exceder los 50 caracteres.");
                if (string.IsNullOrWhiteSpace(user.Role))
                    throw new ArgumentException("El tipo de usuario es obligatorio.");
                if (!new[] { "Empleado", "Visita", "Contratista" }.Contains(user.Role))
                    throw new ArgumentException("Tipo de usuario inválido.");
                
                userRepository.Update(user);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar empleado: " + ex.Message);
            }
        }

        public void DeleteUsers(string userId)
        {
            try
            {
                var user = userRepository.GetById(userId) ?? throw new Exception("Empleado no encontrado.");

                userRepository.Delete(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar empleado: " + ex.Message);
            }
        }

        public List<Users> GetAllEmployees()
        {
            try
            {
                return userRepository.GetAllEmployees();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleados: " + ex.Message);
            }
        }

        public List<Users> GetAll()
        {
            try
            {
                return userRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleados: " + ex.Message);
            }
        }

        public Users GetById(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    throw new ArgumentException("La matrícula no puede estar vacía.");
                var user = userRepository.GetById(userId);
                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleado por ID: " + ex.Message);
            }
        }

        public List<KeyValuePair<string, string>> GetEmployeesForComboBox()
        {
            try
            {
                // Materializar los datos primero
                var users = userRepository.GetAll()
                    .Select(u => new { u.UserId, u.FirstName, u.LastName })
                    .OrderBy(u => u.UserId)
                    .ToList();

                // Convertir a KeyValuePair en memoria
                return users.Select(u => new KeyValuePair<string, string>(
                    u.UserId, $"{u.UserId} - {u.FirstName} {u.LastName}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleados para ComboBox: " + ex.Message);
            }
        }
    }
}
