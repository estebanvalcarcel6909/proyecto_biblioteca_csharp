
using Microsoft.Data.Sqlite;
using system_books.Data;
using system_books.Models;

namespace system_books.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly Database _database;

        public UsuarioRepository(Database database)
        {
            _database = database;
        }

        // Registrar un usuario
        public int Add(Usuario usuario)
        {
            try
            {
                using var connection = _database.GetConnection();
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    INSERT INTO usuarios 
                        (nombre, apellido, correo, telefono, activo)
                    VALUES 
                        (@nombre, @apellido, @correo, @telefono, @activo)
                    RETURNING id;
                ";

                command.Parameters.AddWithValue("@nombre", usuario.Nombre);
                command.Parameters.AddWithValue("@apellido", usuario.Apellido);
                command.Parameters.AddWithValue("@correo", usuario.Correo);
                command.Parameters.AddWithValue("@telefono", usuario.Telefono);
                command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

                return Convert.ToInt32(command.ExecuteScalar());
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "No fue posible registrar el usuario en la base de datos.", ex);
            }
        }

        // Consultar usuario por ID
        public Usuario? GetById(int id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, nombre, apellido, correo, telefono, activo
                FROM usuarios
                WHERE id = @id;
            ";

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapUsuario(reader);
            }

            return null;
        }

        // Consultar todos los usuarios
        public List<Usuario> GetAll()
        {
            var usuarios = new List<Usuario>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, nombre, apellido, correo, telefono, activo
                FROM usuarios
                ORDER BY apellido, nombre;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                usuarios.Add(MapUsuario(reader));
            }

            return usuarios;
        }

        // Buscar por nombre, apellido, correo o teléfono
        public List<Usuario> Search(string criterio)
        {
            var usuarios = new List<Usuario>();

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT id, nombre, apellido, correo, telefono, activo
                FROM usuarios
                WHERE nombre LIKE @criterio
                   OR apellido LIKE @criterio
                   OR correo LIKE @criterio
                   OR telefono LIKE @criterio
                ORDER BY apellido, nombre;
            ";

            command.Parameters.AddWithValue("@criterio", $"%{criterio}%");

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                usuarios.Add(MapUsuario(reader));
            }

            return usuarios;
        }

        // Actualizar usuario
        public bool Update(Usuario usuario)
        {
            try
            {
                using var connection = _database.GetConnection();
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    UPDATE usuarios
                    SET nombre = @nombre,
                        apellido = @apellido,
                        correo = @correo,
                        telefono = @telefono,
                        activo = @activo
                    WHERE id = @id;
                ";

                command.Parameters.AddWithValue("@id", usuario.Id);
                command.Parameters.AddWithValue("@nombre", usuario.Nombre);
                command.Parameters.AddWithValue("@apellido", usuario.Apellido);
                command.Parameters.AddWithValue("@correo", usuario.Correo);
                command.Parameters.AddWithValue("@telefono", usuario.Telefono);
                command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "No fue posible actualizar el usuario.", ex);
            }
        }

        // Eliminar usuario
        public bool Delete(int id)
        {
            try
            {
                using var connection = _database.GetConnection();
                using var command = connection.CreateCommand();

                command.CommandText = @"
                    DELETE FROM usuarios
                    WHERE id = @id;
                ";

                command.Parameters.AddWithValue("@id", id);

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "No fue posible eliminar el usuario.", ex);
            }
        }

        // Contar usuarios
        public int Count()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM usuarios;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // Convertir una fila SQLite en un objeto Usuario
        private static Usuario MapUsuario(SqliteDataReader reader)
        {
            return new Usuario
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Apellido = reader.GetString(2),
                Correo = reader.GetString(3),
                Telefono = reader.GetString(4),
                Activo = reader.GetInt32(5) == 1
            };
        }
    }
}
