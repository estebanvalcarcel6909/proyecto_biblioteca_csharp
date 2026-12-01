
using system_books.Models;

namespace system_books.Repositories
{
    public interface IUsuarioRepository
    {
        // Registrar un usuario
        int Add(Usuario usuario);

        // Consultar un usuario por su ID
        Usuario? GetById(int id);

        // Consultar todos los usuarios
        List<Usuario> GetAll();

        // Buscar usuarios por nombre, apellido, correo o teléfono
        List<Usuario> Search(string criterio);

        // Actualizar un usuario
        bool Update(Usuario usuario);

        // Eliminar un usuario
        bool Delete(int id);

        // Obtener la cantidad total de usuarios
        int Count();
    }
}
