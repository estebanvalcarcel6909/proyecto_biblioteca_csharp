
using system_books.Models;
using system_books.Repositories;

namespace system_books.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // Agregar un usuario
        public void AgregarUsuario(Usuario usuario)
        {
            _usuarioRepository.Add(usuario);
        }

        // Eliminar un usuario por su ID
        public bool EliminarUsuario(int id)
        {
            Usuario? usuario = BuscarPorId(id);

            if (usuario != null)
            {
                return _usuarioRepository.Delete(id);
            }

            return false;
        }

        // Obtener todos los usuarios
        public List<Usuario> ObtenerTodos()
        {
            return _usuarioRepository.GetAll();
        }

        // Buscar usuario por ID
        public Usuario? BuscarPorId(int id)
        {
            return _usuarioRepository.GetById(id);
        }

        // Buscar usuarios por nombre
        public List<Usuario> BuscarPorNombre(string nombre)
        {
            return _usuarioRepository.Search(nombre)
                .Where(usuario =>
                    usuario.Nombre.Contains(
                        nombre,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Buscar usuarios por apellido
        public List<Usuario> BuscarPorApellido(string apellido)
        {
            return _usuarioRepository.Search(apellido)
                .Where(usuario =>
                    usuario.Apellido.Contains(
                        apellido,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Buscar usuarios por correo
        public Usuario? BuscarPorCorreo(string correo)
        {
            return _usuarioRepository.Search(correo)
                .FirstOrDefault(usuario =>
                    usuario.Correo.Equals(
                        correo,
                        StringComparison.OrdinalIgnoreCase));
        }

        // Ordenar usuarios por nombre
        public List<Usuario> OrdenarPorNombre()
        {
            return _usuarioRepository.GetAll()
                .OrderBy(usuario => usuario.Nombre)
                .ThenBy(usuario => usuario.Apellido)
                .ToList();
        }

        // KPI: cantidad total de usuarios
        public int ObtenerTotalUsuarios()
        {
            return _usuarioRepository.Count();
        }

        // KPI: cantidad de usuarios activos
        public int ObtenerUsuariosActivos()
        {
            return _usuarioRepository.GetAll()
                .Count(usuario => usuario.Activo);
        }

        // KPI: cantidad de usuarios inactivos
        public int ObtenerUsuariosInactivos()
        {
            return _usuarioRepository.GetAll()
                .Count(usuario => !usuario.Activo);
        }
    }
}
