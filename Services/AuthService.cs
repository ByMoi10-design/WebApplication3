using WebApplication3.Data;

namespace WebApplication3.Services
{
    public class AuthService
    {
        private readonly ConexionContext _context;


        public AuthService(ConexionContext context)
        {
            _context = context;
        }


        public bool ValidarUsuario(string usuario, string password)
        {

            var existe = _context.Usuarios
                .FirstOrDefault(x =>
                    x.usuario == usuario &&
                    x.password == password
                );


            return existe != null;
        }
    }
}