using TPTDL2.Interfaces;
using TPTDL2.Models;
using Microsoft.AspNetCore.Http; // Necesario para la Session

namespace TPTDL2.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Inyectamos el Repo de usuarios y el Acceso al Contexto HTTP
        public AuthenticationService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public bool Login(string username, string password)
        {
            // 1. Buscamos el usuario en la DB
            Usuario user = _userRepository.GetUser(username, password);

            // 2. Si no existe, login fallido
            if (user == null) return false;

            // 3. Si existe, guardamos sus datos en la SESIÓN
            var session = _httpContextAccessor.HttpContext.Session;
            session.SetString("IsAuthenticated", "true");
            session.SetString("User", user.User);
            session.SetString("Rol", user.Rol); // Guardamos si es Admin o Cliente

            return true;
        }

        public void Logout()
        {
            // Borramos todo de la sesión
            _httpContextAccessor.HttpContext.Session.Clear();
        }

        public bool IsAuthenticated()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            return session.GetString("IsAuthenticated") == "true";
        }

        public bool HasAccessLevel(string requiredRole)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            string userRole = session.GetString("Rol");
            
            // Si el rol guardado coincide con el requerido, tiene permiso
            return userRole == requiredRole;
        }
    }
}