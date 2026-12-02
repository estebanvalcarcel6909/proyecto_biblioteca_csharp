
using System;
using System.Collections.Generic;
using System.Linq;
using system_books.Models;
using system_books.Repositories;

namespace system_books.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _libroRepository;

        public LibroService(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository
                ?? throw new ArgumentNullException(nameof(libroRepository));
        }

        // Agregar un libro
        public int AgregarLibro(Libro libro)
        {
            ValidarLibro(libro);

            if (BuscarPorISBN(libro.ISBN) != null)
            {
                throw new InvalidOperationException(
                    "Ya existe un libro registrado con ese ISBN.");
            }

            return _libroRepository.Add(libro);
        }

        // Obtener todos los libros
        public List<Libro> ObtenerTodos()
        {
            return _libroRepository.GetAll();
        }

        // Buscar libro por ID
        public Libro? BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El ID del libro debe ser válido.");
            }

            return _libroRepository.GetById(id);
        }

        // Buscar libros por título, autor o ISBN
        public List<Libro> Buscar(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
            {
                return new List<Libro>();
            }

            return _libroRepository.Search(criterio.Trim());
        }

        // Buscar libro por ISBN
        public Libro? BuscarPorISBN(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                return null;
            }

            return _libroRepository.Search(isbn.Trim())
                .FirstOrDefault(libro =>
                    string.Equals(
                        libro.ISBN,
                        isbn.Trim(),
                        StringComparison.OrdinalIgnoreCase));
        }

        // Buscar libros por título
        public List<Libro> BuscarPorTitulo(string titulo)
        {
            return Buscar(titulo)
                .Where(libro =>
                    libro.Titulo.Contains(
                        titulo,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Buscar libros por autor
        public List<Libro> BuscarPorAutor(string autor)
        {
            return Buscar(autor)
                .Where(libro =>
                    libro.Autor.Contains(
                        autor,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Actualizar un libro
        public bool ActualizarLibro(Libro libro)
        {
            ValidarLibro(libro);

            Libro? existente = BuscarPorId(libro.Id);

            if (existente == null)
            {
                return false;
            }

            Libro? libroConMismoISBN = BuscarPorISBN(libro.ISBN);

            if (libroConMismoISBN != null &&
                libroConMismoISBN.Id != libro.Id)
            {
                throw new InvalidOperationException(
                    "Ya existe otro libro con ese ISBN.");
            }

            return _libroRepository.Update(libro);
        }

        // Eliminar un libro por ISBN
        public bool EliminarLibro(string isbn)
        {
            Libro? libro = BuscarPorISBN(isbn);

            if (libro == null)
            {
                return false;
            }

            if (!libro.Disponible)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar un libro que está prestado.");
            }

            return _libroRepository.Delete(libro.Id);
        }

        // Ordenar libros por título
        public List<Libro> OrdenarPorTitulo()
        {
            return ObtenerTodos()
                .OrderBy(libro => libro.Titulo)
                .ToList();
        }

        // Ordenar libros por año
        public List<Libro> OrdenarPorAnio()
        {
            return ObtenerTodos()
                .OrderBy(libro => libro.AnioPublicacion)
                .ToList();
        }

        // KPI: total de libros
        public int ObtenerTotalLibros()
        {
            return _libroRepository.Count();
        }

        // KPI: libros disponibles
        public int ObtenerLibrosDisponibles()
        {
            return ObtenerTodos()
                .Count(libro => libro.Disponible);
        }

        // KPI: libros prestados
        public int ObtenerLibrosPrestados()
        {
            return ObtenerTodos()
                .Count(libro => !libro.Disponible);
        }

        // Validaciones
        private static void ValidarLibro(Libro libro)
        {
            if (libro == null)
            {
                throw new ArgumentNullException(nameof(libro));
            }

            if (string.IsNullOrWhiteSpace(libro.Titulo))
            {
                throw new ArgumentException(
                    "El título del libro es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(libro.Autor))
            {
                throw new ArgumentException(
                    "El autor del libro es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(libro.ISBN))
            {
                throw new ArgumentException(
                    "El ISBN del libro es obligatorio.");
            }

            if (libro.AnioPublicacion <= 0 ||
                libro.AnioPublicacion > DateTime.Now.Year)
            {
                throw new ArgumentException(
                    "El año de publicación no es válido.");
            }
        }
    }
}
