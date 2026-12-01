using Microsoft.Data.Sqlite;
using system_books.Data;
using system_books.Models;

namespace system_books.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly Database _database;

        public PrestamoRepository(Database database)
        {
            _database = database;
        }

        // Registrar préstamo
        public int Add(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO prestamos
                    (libro_id, usuario_id, fecha_prestamo,
                     fecha_limite, fecha_devolucion, estado)
                VALUES
                    (@libroId, @usuarioId, @fechaPrestamo,
                     @fechaLimite, @fechaDevolucion, @estado)
                RETURNING id;
            ";

            command.Parameters.AddWithValue("@libroId", prestamo.Libro.Id);
            command.Parameters.AddWithValue("@usuarioId", prestamo.Usuario.Id);
            command.Parameters.AddWithValue("@fechaPrestamo",
                prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@fechaLimite",
                prestamo.FechaVencimiento.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@fechaDevolucion",
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd")
                    : DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Consultar préstamo por ID
        public Prestamo? GetById(int id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT p.id, p.libro_id, p.usuario_id,
                       p.fecha_prestamo, p.fecha_limite,
                       p.fecha_devolucion, p.estado
                FROM prestamos p
                WHERE p.id = @id;
            ";

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapPrestamo(reader);
            }

            return null;
        }

        // Consultar todos los préstamos
        public List<Prestamo> GetAll()
        {
            var prestamos = new List<Prestamo>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT p.id, p.libro_id, p.usuario_id,
                       p.fecha_prestamo, p.fecha_limite,
                       p.fecha_devolucion, p.estado
                FROM prestamos p
                ORDER BY p.id DESC;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                prestamos.Add(MapPrestamo(reader));
            }

            return prestamos;
        }

        // Consultar préstamos de un usuario
        public List<Prestamo> GetByUsuario(int usuarioId)
        {
            var prestamos = new List<Prestamo>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT p.id, p.libro_id, p.usuario_id,
                       p.fecha_prestamo, p.fecha_limite,
                       p.fecha_devolucion, p.estado
                FROM prestamos p
                WHERE p.usuario_id = @usuarioId
                ORDER BY p.id DESC;
            ";

            command.Parameters.AddWithValue("@usuarioId", usuarioId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                prestamos.Add(MapPrestamo(reader));
            }

            return prestamos;
        }

        // Consultar préstamos de un libro
        public List<Prestamo> GetByLibro(int libroId)
        {
            var prestamos = new List<Prestamo>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT p.id, p.libro_id, p.usuario_id,
                       p.fecha_prestamo, p.fecha_limite,
                       p.fecha_devolucion, p.estado
                FROM prestamos p
                WHERE p.libro_id = @libroId
                ORDER BY p.id DESC;
            ";

            command.Parameters.AddWithValue("@libroId", libroId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                prestamos.Add(MapPrestamo(reader));
            }

            return prestamos;
        }

        // Consultar préstamos activos
        public List<Prestamo> GetPrestamosActivos()
        {
            var prestamos = new List<Prestamo>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT p.id, p.libro_id, p.usuario_id,
                       p.fecha_prestamo, p.fecha_limite,
                       p.fecha_devolucion, p.estado
                FROM prestamos p
                WHERE p.estado = @estado
                ORDER BY p.fecha_limite;
            ";

            command.Parameters.AddWithValue("@estado",
                EstadoPrestamo.Activo.ToString());

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                prestamos.Add(MapPrestamo(reader));
            }

            return prestamos;
        }

        // Actualizar préstamo
        public bool Update(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE prestamos
                SET libro_id = @libroId,
                    usuario_id = @usuarioId,
                    fecha_prestamo = @fechaPrestamo,
                    fecha_limite = @fechaLimite,
                    fecha_devolucion = @fechaDevolucion,
                    estado = @estado
                WHERE id = @id;
            ";

            command.Parameters.AddWithValue("@id", prestamo.Id);
            command.Parameters.AddWithValue("@libroId", prestamo.Libro.Id);
            command.Parameters.AddWithValue("@usuarioId", prestamo.Usuario.Id);
            command.Parameters.AddWithValue("@fechaPrestamo",
                prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@fechaLimite",
                prestamo.FechaVencimiento.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@fechaDevolucion",
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd")
                    : DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());

            return command.ExecuteNonQuery() > 0;
        }

        // Contar todos los préstamos
        public int Count()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM prestamos;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Contar préstamos activos
        public int CountActivos()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COUNT(*)
                FROM prestamos
                WHERE estado = @estado;
            ";

            command.Parameters.AddWithValue("@estado",
                EstadoPrestamo.Activo.ToString());

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Convertir una fila SQLite en un objeto Prestamo
        private Prestamo MapPrestamo(SqliteDataReader reader)
        {
            int libroId = reader.GetInt32(1);
            int usuarioId = reader.GetInt32(2);

            var libroRepository = new LibroRepository(_database);
            var usuarioRepository = new UsuarioRepository(_database);

            Libro? libro = libroRepository.GetById(libroId);
            Usuario? usuario = usuarioRepository.GetById(usuarioId);

            if (libro == null || usuario == null)
            {
                throw new InvalidOperationException(
                    "No se pudo recuperar el libro o el usuario del préstamo.");
            }

            return new Prestamo
            {
                Id = reader.GetInt32(0),
                Libro = libro,
                Usuario = usuario,
                FechaPrestamo = DateTime.Parse(reader.GetString(3)),
                FechaVencimiento = DateTime.Parse(reader.GetString(4)),
                FechaDevolucion = reader.IsDBNull(5)
                    ? null
                    : DateTime.Parse(reader.GetString(5)),
                Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(6))
            };
        }
    }
}