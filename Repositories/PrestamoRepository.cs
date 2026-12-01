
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

        // Registrar préstamo y actualizar disponibilidad del libro
        public int RegistrarPrestamo(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Comprobar que el usuario exista y esté activo
                using (var usuarioCommand = connection.CreateCommand())
                {
                    usuarioCommand.Transaction = transaction;
                    usuarioCommand.CommandText = @"
                        SELECT activo
                        FROM usuarios
                        WHERE id = @usuarioId;
                    ";

                    usuarioCommand.Parameters.AddWithValue(
                        "@usuarioId", prestamo.Usuario.Id);

                    object? resultado = usuarioCommand.ExecuteScalar();

                    if (resultado == null)
                    {
                        throw new InvalidOperationException(
                            "El usuario no existe.");
                    }

                    if (Convert.ToInt32(resultado) != 1)
                    {
                        throw new InvalidOperationException(
                            "El usuario está inactivo y no puede solicitar préstamos.");
                    }
                }

                // Comprobar que el libro exista y esté disponible
                using (var libroCommand = connection.CreateCommand())
                {
                    libroCommand.Transaction = transaction;
                    libroCommand.CommandText = @"
                        SELECT disponible
                        FROM libros
                        WHERE id = @libroId;
                    ";

                    libroCommand.Parameters.AddWithValue(
                        "@libroId", prestamo.Libro.Id);

                    object? resultado = libroCommand.ExecuteScalar();

                    if (resultado == null)
                    {
                        throw new InvalidOperationException(
                            "El libro no existe.");
                    }

                    if (Convert.ToInt32(resultado) != 1)
                    {
                        throw new InvalidOperationException(
                            "El libro no está disponible.");
                    }
                }

                // Insertar el préstamo
                int prestamoId;

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                        INSERT INTO prestamos
                            (libro_id, usuario_id, fecha_prestamo,
                             fecha_limite, fecha_devolucion, estado)
                        VALUES
                            (@libroId, @usuarioId, @fechaPrestamo,
                             @fechaLimite, NULL, @estado)
                        RETURNING id;
                    ";

                    command.Parameters.AddWithValue(
                        "@libroId", prestamo.Libro.Id);

                    command.Parameters.AddWithValue(
                        "@usuarioId", prestamo.Usuario.Id);

                    command.Parameters.AddWithValue(
                        "@fechaPrestamo",
                        prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@fechaLimite",
                        prestamo.FechaVencimiento.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@estado", EstadoPrestamo.Activo.ToString());

                    prestamoId = Convert.ToInt32(command.ExecuteScalar());
                }

                // Marcar el libro como no disponible
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                        UPDATE libros
                        SET disponible = 0
                        WHERE id = @libroId
                          AND disponible = 1;
                    ";

                    command.Parameters.AddWithValue(
                        "@libroId", prestamo.Libro.Id);

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "No fue posible actualizar la disponibilidad del libro.");
                    }
                }

                transaction.Commit();

                return prestamoId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Registrar devolución y actualizar disponibilidad del libro
        public bool RegistrarDevolucion(int prestamoId)
        {
            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                int libroId;

                // Consultar el préstamo y comprobar que esté activo
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                        SELECT libro_id
                        FROM prestamos
                        WHERE id = @id
                          AND estado = @estado;
                    ";

                    command.Parameters.AddWithValue("@id", prestamoId);
                    command.Parameters.AddWithValue(
                        "@estado", EstadoPrestamo.Activo.ToString());

                    object? resultado = command.ExecuteScalar();

                    if (resultado == null)
                    {
                        throw new InvalidOperationException(
                            "El préstamo no existe o ya fue devuelto.");
                    }

                    libroId = Convert.ToInt32(resultado);
                }

                // Actualizar el préstamo
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                        UPDATE prestamos
                        SET fecha_devolucion = @fechaDevolucion,
                            estado = @estado
                        WHERE id = @id
                          AND estado = @estadoAnterior;
                    ";

                    command.Parameters.AddWithValue(
                        "@fechaDevolucion",
                        DateTime.Now.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@estado", EstadoPrestamo.Devuelto.ToString());

                    command.Parameters.AddWithValue("@id", prestamoId);

                    command.Parameters.AddWithValue(
                        "@estadoAnterior", EstadoPrestamo.Activo.ToString());

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "No fue posible registrar la devolución.");
                    }
                }

                // Marcar el libro como disponible
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                        UPDATE libros
                        SET disponible = 1
                        WHERE id = @libroId;
                    ";

                    command.Parameters.AddWithValue("@libroId", libroId);

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "No fue posible actualizar la disponibilidad del libro.");
                    }
                }

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Registrar un préstamo mediante la operación transaccional
        public int Add(Prestamo prestamo)
        {
            return RegistrarPrestamo(prestamo);
        }

        // Consultar préstamo por ID
        public Prestamo? GetById(int id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, libro_id, usuario_id, fecha_prestamo,
                       fecha_limite, fecha_devolucion, estado
                FROM prestamos
                WHERE id = @id;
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
            return ObtenerPrestamos(@"
                SELECT id, libro_id, usuario_id, fecha_prestamo,
                       fecha_limite, fecha_devolucion, estado
                FROM prestamos
                ORDER BY fecha_prestamo DESC;
            ");
        }

        // Consultar préstamos de un usuario
        public List<Prestamo> GetByUsuario(int usuarioId)
        {
            return ObtenerPrestamos(@"
                SELECT id, libro_id, usuario_id, fecha_prestamo,
                       fecha_limite, fecha_devolucion, estado
                FROM prestamos
                WHERE usuario_id = @id
                ORDER BY fecha_prestamo DESC;
            ", usuarioId);
        }

        // Consultar préstamos de un libro
        public List<Prestamo> GetByLibro(int libroId)
        {
            return ObtenerPrestamos(@"
                SELECT id, libro_id, usuario_id, fecha_prestamo,
                       fecha_limite, fecha_devolucion, estado
                FROM prestamos
                WHERE libro_id = @id
                ORDER BY fecha_prestamo DESC;
            ", libroId);
        }

        // Consultar préstamos activos
        public List<Prestamo> GetPrestamosActivos()
        {
            return ObtenerPrestamos(@"
                SELECT id, libro_id, usuario_id, fecha_prestamo,
                       fecha_limite, fecha_devolucion, estado
                FROM prestamos
                WHERE estado = @estado
                ORDER BY fecha_prestamo DESC;
            ", EstadoPrestamo.Activo.ToString(), "@estado");
        }

        // Actualizar un préstamo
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

            command.Parameters.AddWithValue(
                "@fechaPrestamo",
                prestamo.FechaPrestamo.ToString("yyyy-MM-dd"));

            command.Parameters.AddWithValue(
                "@fechaLimite",
                prestamo.FechaVencimiento.ToString("yyyy-MM-dd"));

            command.Parameters.AddWithValue(
                "@fechaDevolucion",
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd")
                    : DBNull.Value);

            command.Parameters.AddWithValue(
                "@estado", prestamo.Estado.ToString());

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

            command.Parameters.AddWithValue(
                "@estado", EstadoPrestamo.Activo.ToString());

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Método auxiliar para consultas
        private List<Prestamo> ObtenerPrestamos(
            string sql,
            object? valor = null,
            string nombreParametro = "@id")
        {
            var prestamos = new List<Prestamo>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = sql;

            if (valor != null)
            {
                command.Parameters.AddWithValue(nombreParametro, valor);
            }

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                prestamos.Add(MapPrestamo(reader));
            }

            return prestamos;
        }

        // Convertir una fila de SQLite en un objeto Prestamo
        private Prestamo MapPrestamo(SqliteDataReader reader)
        {
            int libroId = reader.GetInt32(1);
            int usuarioId = reader.GetInt32(2);

            var libroRepository = new LibroRepository(_database);
            var usuarioRepository = new UsuarioRepository(_database);

            Libro libro = libroRepository.GetById(libroId)
                ?? throw new InvalidOperationException(
                    "No se encontró el libro asociado al préstamo.");

            Usuario usuario = usuarioRepository.GetById(usuarioId)
                ?? throw new InvalidOperationException(
                    "No se encontró el usuario asociado al préstamo.");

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
                Estado = Enum.Parse<EstadoPrestamo>(
                    reader.GetString(6))
            };
        }
    }
}
