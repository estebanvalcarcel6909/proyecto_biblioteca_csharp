
using Microsoft.Data.Sqlite;
using system_books.Data;
using system_books.Models;

namespace system_books.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly Database _database;

        public LibroRepository(Database database)
        {
            _database = database;
        }

        // Registrar un libro
        public int Add(Libro libro)
        {
            try
            {
                using var connection = _database.GetConnection();
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    INSERT INTO libros (isbn, titulo, autor, anio, disponible)
                    VALUES (@isbn, @titulo, @autor, @anio, @disponible)
                    RETURNING id;
                ";

                command.Parameters.AddWithValue("@isbn", libro.ISBN);
                command.Parameters.AddWithValue("@titulo", libro.Titulo);
                command.Parameters.AddWithValue("@autor", libro.Autor);
                command.Parameters.AddWithValue("@anio", libro.AnioPublicacion);
                command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

                return Convert.ToInt32(command.ExecuteScalar());
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "No fue posible registrar el libro en la base de datos.", ex);
            }
        }

        // Consultar un libro por ID
        public Libro? GetById(int id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, isbn, titulo, autor, anio, disponible
                FROM libros
                WHERE id = @id;
            ";

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapLibro(reader);
            }

            return null;
        }

        // Consultar todos los libros
        public List<Libro> GetAll()
        {
            var libros = new List<Libro>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, isbn, titulo, autor, anio, disponible
                FROM libros
                ORDER BY titulo;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                libros.Add(MapLibro(reader));
            }

            return libros;
        }

        // Buscar por título, autor o ISBN
        public List<Libro> Search(string criterio)
        {
            var libros = new List<Libro>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, isbn, titulo, autor, anio, disponible
                FROM libros
                WHERE titulo LIKE @criterio
                   OR autor LIKE @criterio
                   OR isbn LIKE @criterio
                ORDER BY titulo;
            ";

            command.Parameters.AddWithValue("@criterio", $"%{criterio}%");

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                libros.Add(MapLibro(reader));
            }

            return libros;
        }

        // Actualizar un libro
        public bool Update(Libro libro)
        {
            try
            {
                using var connection = _database.GetConnection();
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    UPDATE libros
                    SET isbn = @isbn,
                        titulo = @titulo,
                        autor = @autor,
                        anio = @anio,
                        disponible = @disponible
                    WHERE id = @id;
                ";

                command.Parameters.AddWithValue("@id", libro.Id);
                command.Parameters.AddWithValue("@isbn", libro.ISBN);
                command.Parameters.AddWithValue("@titulo", libro.Titulo);
                command.Parameters.AddWithValue("@autor", libro.Autor);
                command.Parameters.AddWithValue("@anio", libro.AnioPublicacion);
                command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "No fue posible actualizar el libro.", ex);
            }
        }

        // Eliminar un libro
        public bool Delete(int id)
        {
            try
            {
                using var connection = _database.GetConnection();
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    DELETE FROM libros
                    WHERE id = @id;
                ";

                command.Parameters.AddWithValue("@id", id);

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "No fue posible eliminar el libro.", ex);
            }
        }

        // Obtener cantidad total de libros
        public int Count()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM libros;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Convertir una fila de SQLite en un objeto Libro
        private static Libro MapLibro(SqliteDataReader reader)
        {
            return new Libro
            {
                Id = reader.GetInt32(0),
                ISBN = reader.GetString(1),
                Titulo = reader.GetString(2),
                Autor = reader.GetString(3),
                AnioPublicacion = reader.GetInt32(4),
                Disponible = reader.GetInt32(5) == 1
            };
        }
    }
}
