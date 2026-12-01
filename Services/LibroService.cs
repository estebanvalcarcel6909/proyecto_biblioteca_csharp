using system_books.Models;
using system_books.Repositories;

namespace system_books.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _libroRepository;

        public LibroService(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        // Agregar un libro
        public void AgregarLibro(Libro libro)
        {
            _libroRepository.Add(libro);
        }

        // Eliminar un libro por su ISBN
        public bool EliminarLibro(string isbn)
        {
            Libro? libro = BuscarPorISBN(isbn);

            if (libro != null)
            {
                return _libroRepository.Delete(libro.Id);
            }

            return false;
        }

        // Obtener todos los libros
        public List<Libro> ObtenerTodos()
        {
            return _libroRepository.GetAll();
        }

        // Buscar libro por ISBN
        public Libro? BuscarPorISBN(string isbn)
        {
            return _libroRepository.Search(isbn)
                .FirstOrDefault(libro =>
                    libro.ISBN.Equals(isbn,
                        StringComparison.OrdinalIgnoreCase));
        }

        // Buscar libros por título
        public List<Libro> BuscarPorTitulo(string titulo)
        {
            return _libroRepository.Search(titulo)
                .Where(libro =>
                    libro.Titulo.Contains(titulo,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Buscar libros por autor
        public List<Libro> BuscarPorAutor(string autor)
        {
            return _libroRepository.Search(autor)
                .Where(libro =>
                    libro.Autor.Contains(autor,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Ordenar libros por título
        public List<Libro> OrdenarPorTitulo()
        {
            return _libroRepository.GetAll()
                .OrderBy(libro => libro.Titulo)
                .ToList();
        }

        // Ordenar libros por año de publicación
        public List<Libro> OrdenarPorAnio()
        {
            return _libroRepository.GetAll()
                .OrderBy(libro => libro.AnioPublicacion)
                .ToList();
        }

        // KPI: cantidad total de libros
        public int ObtenerTotalLibros()
        {
            return _libroRepository.Count();
        }

        // KPI: cantidad de libros disponibles
        public int ObtenerLibrosDisponibles()
        {
            return _libroRepository.GetAll()
                .Count(libro => libro.Disponible);
        }

        // KPI: cantidad de libros prestados
        public int ObtenerLibrosPrestados()
        {
            return _libroRepository.GetAll()
                .Count(libro => !libro.Disponible);
        }
    }
}