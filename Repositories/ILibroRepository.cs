
using system_books.Models;

namespace system_books.Repositories
{
    public interface ILibroRepository
    {
        // Registrar un libro
        int Add(Libro libro);

        // Consultar un libro por su ID
        Libro? GetById(int id);

        // Consultar todos los libros
        List<Libro> GetAll();

        // Buscar libros por título, autor o ISBN
        List<Libro> Search(string criterio);

        // Actualizar un libro
        bool Update(Libro libro);

        // Eliminar un libro
        bool Delete(int id);

        // Obtener la cantidad total de libros
        int Count();
    }
}
