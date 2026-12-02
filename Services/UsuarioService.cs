
using system_books.Models;
using system_books.Repositories;

namespace system_books.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository
                ?? throw new ArgumentNullException(nameof(usuarioRepository));
        }

        // REGISTRAR USUARIO
        public int AgregarUsuario(Usuario usuario)
        {
            ValidarUsuario(usuario);

            if (BuscarPorCorreo(usuario.Correo) != null)
                throw new InvalidOperationException(
                    "Ya existe un usuario registrado con ese correo.");

            return _usuarioRepository.Add(usuario);
        }

        // OBTENER USUARIOS
        public List<Usuario> ObtenerTodos()
        {
            return _usuarioRepository.GetAll();
        }

        public Usuario? BuscarPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser positivo.");

            return _usuarioRepository.GetById(id);
        }

        // BÚSQUEDAS
        public List<Usuario> Buscar(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
                throw new ArgumentException(
                    "El criterio de búsqueda es obligatorio.");

            return _usuarioRepository.Search(criterio.Trim());
        }

        public List<Usuario> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");

            return _usuarioRepository.Search(nombre.Trim())
                .Where(usuario => usuario.Nombre.Contains(
                    nombre.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Usuario> BuscarPorApellido(string apellido)
        {
            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido es obligatorio.");

            return _usuarioRepository.Search(apellido.Trim())
                .Where(usuario => usuario.Apellido.Contains(
                    apellido.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Usuario? BuscarPorCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                throw new ArgumentException("El correo es obligatorio.");

            return _usuarioRepository.Search(correo.Trim())
                .FirstOrDefault(usuario => usuario.Correo.Equals(
                    correo.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // ACTUALIZAR USUARIO
        public bool ActualizarUsuario(Usuario usuario)
        {
            ValidarUsuario(usuario);

            Usuario? existente = BuscarPorId(usuario.Id);

            if (existente == null)
                return false;

            Usuario? mismoCorreo = BuscarPorCorreo(usuario.Correo);

            if (mismoCorreo != null && mismoCorreo.Id != usuario.Id)
                throw new InvalidOperationException(
                    "Otro usuario ya tiene registrado ese correo.");

            return _usuarioRepository.Update(usuario);
        }

        // ELIMINAR USUARIO
        public bool EliminarUsuario(int id)
        {
            Usuario? usuario = BuscarPorId(id);

            if (usuario == null)
                return false;

            return _usuarioRepository.Delete(id);
        }

        // ORDENAMIENTO
        public List<Usuario> OrdenarPorNombre()
        {
            return _usuarioRepository.GetAll()
                .OrderBy(usuario => usuario.Nombre)
                .ThenBy(usuario => usuario.Apellido)
                .ToList();
        }

        // ESTADÍSTICAS
        public int ObtenerTotalUsuarios()
        {
            return _usuarioRepository.Count();
        }

        public int ObtenerUsuariosActivos()
        {
            return _usuarioRepository.GetAll()
                .Count(usuario => usuario.Activo);
        }

        public int ObtenerUsuariosInactivos()
        {
            return _usuarioRepository.GetAll()
                .Count(usuario => !usuario.Activo);
        }

        // VALIDACIONES
        private static void ValidarUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Apellido))
                throw new ArgumentException("El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Correo))
                throw new ArgumentException("El correo es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Telefono))
                throw new ArgumentException("El teléfono es obligatorio.");

            if (!usuario.Correo.Contains('@'))
                throw new ArgumentException("El correo no tiene un formato válido.");
        }
    }
}
