
using Microsoft.Data.Sqlite;

namespace system_books.Data
{
    public class Database
    {
        private readonly string _connectionString;

        public Database()
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SystemBooks");

            Directory.CreateDirectory(carpeta);

            string rutaBaseDatos = Path.Combine(carpeta, "biblioteca.db");

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = rutaBaseDatos,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            };

            _connectionString = builder.ToString();
        }

        // Obtener una conexión abierta a SQLite
        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();

            return connection;
        }

        // Inicializar la base de datos y crear las tablas
        public void Initialize()
        {
            using var connection = GetConnection();

            string sql = @"
                CREATE TABLE IF NOT EXISTS libros (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    isbn TEXT NOT NULL UNIQUE,
                    titulo TEXT NOT NULL,
                    autor TEXT NOT NULL,
                    anio INTEGER NOT NULL CHECK (anio >= 0),
                    disponible INTEGER NOT NULL DEFAULT 1
                        CHECK (disponible IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS usuarios (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre TEXT NOT NULL,
                    apellido TEXT NOT NULL,
                    correo TEXT NOT NULL UNIQUE,
                    telefono TEXT NOT NULL,
                    activo INTEGER NOT NULL DEFAULT 1
                        CHECK (activo IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS prestamos (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    libro_id INTEGER NOT NULL,
                    usuario_id INTEGER NOT NULL,
                    fecha_prestamo TEXT NOT NULL,
                    fecha_limite TEXT NOT NULL,
                    fecha_devolucion TEXT,
                    estado TEXT NOT NULL
                        CHECK (estado IN ('Activo', 'Devuelto', 'Vencido')),

                    FOREIGN KEY (libro_id)
                        REFERENCES libros(id),

                    FOREIGN KEY (usuario_id)
                        REFERENCES usuarios(id)
                ) STRICT;

                CREATE INDEX IF NOT EXISTS idx_prestamos_libro
                    ON prestamos(libro_id);

                CREATE INDEX IF NOT EXISTS idx_prestamos_usuario
                    ON prestamos(usuario_id);
            ";

            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}
