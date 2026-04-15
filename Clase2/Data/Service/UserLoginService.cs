using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;

namespace NucleoAccess.Services
{
    public class UserLoginService
    {
        private readonly UserLoginRepository userLoginRepository;

        public UserLoginService(UserLoginRepository userLoginRepository)
        {
            this.userLoginRepository = userLoginRepository;
        }

        public UsersLogin Authenticate(string userId, string password)
        {
            try
            {
                var user = userLoginRepository.GetById(userId) ?? throw new ArgumentException("Usuario o contraseña incorrecta.");
                if (user.Password != password)
                    throw new ArgumentException("Usuario o contraseña incorrecta.");
                return user;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al autenticar: " + ex.Message, ex);
            }
        }
    }
}
