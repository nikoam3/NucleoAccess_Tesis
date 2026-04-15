using NucleoAccess.Data.Models;
using System;
using System.Linq;

namespace NucleoAccess.Data.Repository
{
    public class UserLoginRepository
    {
        private readonly NucleoAccessContext context;

        public UserLoginRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public UsersLogin GetById(string userId)
        {
            try
            {
                return context.UsersLogin.FirstOrDefault(u => u.UserId == userId);
                
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuarios: " + ex.Message);
            }
        }
    }
}
