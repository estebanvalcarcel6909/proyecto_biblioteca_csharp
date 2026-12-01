
using System;
using System.Linq;
using system_books.Models;
using system_books.Services;
using system_books.Data;
using system_books.Repositories;

namespace system_books.Examples
{
    public class ServiciosDemo
    {
        public static void MostrarDemostracion()
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine(" PRUEBAS DE LOS SERVICIOS CON SQLITE");
            Console.WriteLine("====================================");

            try
            {
                Database database = new Database();
                database.Initialize();

                // 1. LIBROS
                ILibroRepository libroRepository =
                    new LibroRepository(database);

                LibroService libroService =
                    new LibroService(libroRepository);

                string identificador =
                    Guid.NewGuid().ToString("N").Substring(0, 8);

                string isbn1 = "ISBN-" + identificador + "-01";
                string isbn2 = "ISBN-" + identificador + "-02";

                Libro libro1 = new Libro(
                    0,
                    "Cien años de soledad",
                    "Gabriel García Márquez",
                    isbn1,
                    1967);

                Libro libro2 = new Libro(
                    0,
                    "El principito",
                    "Antoine de Saint-Exupéry",
                    isbn2,
                    1943);

                libroService.AgregarLibro(libro1);
                libroService.AgregarLibro(libro2);

                Libro? libroGuardado1 = libroService
                    .ObtenerTodos()
                    .FirstOrDefault(l => l.ISBN == isbn1);

                Libro? libroGuardado2 = libroService
                    .ObtenerTodos()
                    .FirstOrDefault(l => l.ISBN == isbn2);

                if (libroGuardado1 == null || libroGuardado2 == null)
                {
                    throw new InvalidOperationException(
                        "No fue posible recuperar los libros registrados.");
                }

                Console.WriteLine("\nLIBROS REGISTRADOS:");

                foreach (Libro libro in libroService.ObtenerTodos())
                    Console.WriteLine(libro.ResumenCorto());

                Console.WriteLine("\nBuscar por ISBN:");
                Console.WriteLine(
                    libroService.BuscarPorISBN(isbn1)?.ResumenCorto()
                    ?? "Libro no encontrado.");

                Console.WriteLine("\nLibros ordenados por título:");

                foreach (Libro libro in libroService.OrdenarPorTitulo())
                    Console.WriteLine(libro.Titulo);

                Console.WriteLine("\nIndicadores de libros:");
                Console.WriteLine(
                    $"Total: {libroService.ObtenerTotalLibros()}");

                Console.WriteLine(
                    $"Disponibles: {libroService.ObtenerLibrosDisponibles()}");

                Console.WriteLine(
                    $"Prestados: {libroService.ObtenerLibrosPrestados()}");

                // 2. USUARIOS
                IUsuarioRepository usuarioRepository =
                    new UsuarioRepository(database);

                UsuarioService usuarioService =
                    new UsuarioService(usuarioRepository);

                string correo1 = "carlos" + identificador + "@gmail.com";
                string correo2 = "ana" + identificador + "@gmail.com";

                Usuario usuario1 = new Usuario(
                    0,
                    "Carlos",
                    "Pérez",
                    correo1,
                    "3001111111");

                Usuario usuario2 = new Usuario(
                    0,
                    "Ana",
                    "Gómez",
                    correo2,
                    "3002222222");

                usuarioService.AgregarUsuario(usuario1);
                usuarioService.AgregarUsuario(usuario2);

                Usuario? usuarioGuardado1 = usuarioService
                    .ObtenerTodos()
                    .FirstOrDefault(u => u.Correo == correo1);

                Usuario? usuarioGuardado2 = usuarioService
                    .ObtenerTodos()
                    .FirstOrDefault(u => u.Correo == correo2);

                if (usuarioGuardado1 == null || usuarioGuardado2 == null)
                {
                    throw new InvalidOperationException(
                        "No fue posible recuperar los usuarios registrados.");
                }

                Console.WriteLine("\nUSUARIOS REGISTRADOS:");

                foreach (Usuario usuario in usuarioService.ObtenerTodos())
                    Console.WriteLine(usuario.ResumenCorto());

                Console.WriteLine("\nBuscar usuario por ID:");

                Console.WriteLine(
                    usuarioService.BuscarPorId(usuarioGuardado1.Id)
                    ?.ResumenCorto() ?? "Usuario no encontrado.");

                Console.WriteLine("\nIndicadores de usuarios:");

                Console.WriteLine(
                    $"Total: {usuarioService.ObtenerTotalUsuarios()}");

                Console.WriteLine(
                    $"Activos: {usuarioService.ObtenerUsuariosActivos()}");

                Console.WriteLine(
                    $"Inactivos: {usuarioService.ObtenerUsuariosInactivos()}");

                // 3. PRÉSTAMOS
                IPrestamoRepository prestamoRepository =
                    new PrestamoRepository(database);

                PrestamoService prestamoService =
                    new PrestamoService(prestamoRepository);

                Prestamo prestamo1 = new Prestamo(
                    0,
                    libroGuardado1,
                    usuarioGuardado1,
                    DateTime.Now,
                    DateTime.Now.AddDays(15));

                Prestamo prestamo2 = new Prestamo(
                    0,
                    libroGuardado2,
                    usuarioGuardado2,
                    DateTime.Now,
                    DateTime.Now.AddDays(15));

                int idPrestamo1 =
                    prestamoService.AgregarPrestamo(prestamo1);

                int idPrestamo2 =
                    prestamoService.AgregarPrestamo(prestamo2);

                Console.WriteLine("\nPRÉSTAMOS REGISTRADOS:");

                foreach (Prestamo prestamo in prestamoService.ObtenerTodos())
                    Console.WriteLine(prestamo.ResumenCorto());

                Console.WriteLine("\nBuscar préstamo por ID:");

                Console.WriteLine(
                    prestamoService.BuscarPorId(idPrestamo1)
                    ?.ResumenCorto() ?? "Préstamo no encontrado.");

                // 4. DEVOLUCIÓN TRANSACCIONAL
                Console.WriteLine("\nREGISTRAR DEVOLUCIÓN:");

                bool devolucionCorrecta =
                    prestamoService.DevolverPrestamo(idPrestamo1);

                Console.WriteLine(
                    devolucionCorrecta
                    ? "Devolución registrada correctamente."
                    : "No fue posible registrar la devolución.");

                Console.WriteLine("\nPRÉSTAMOS DESPUÉS DE LA DEVOLUCIÓN:");

                foreach (Prestamo prestamo in prestamoService.ObtenerTodos())
                    Console.WriteLine(prestamo.ResumenCorto());

                // 5. INDICADORES DE PRÉSTAMOS
                Console.WriteLine("\nINDICADORES DE PRÉSTAMOS:");

                Console.WriteLine(
                    $"Total: {prestamoService.ObtenerTotalPrestamos()}");

                Console.WriteLine(
                    $"Activos: {prestamoService.ObtenerPrestamosActivos()}");

                Console.WriteLine(
                    $"Vencidos: {prestamoService.ObtenerPrestamosVencidos()}");

                Console.WriteLine(
                    $"Devueltos: {prestamoService.ObtenerPrestamosDevueltos()}");

                Console.WriteLine(
                    $"Promedio de días: {prestamoService.ObtenerPromedioDiasPrestamo()}");

                Console.WriteLine("\n====================================");
                Console.WriteLine(" FIN DE LAS PRUEBAS DE SERVICIOS");
                Console.WriteLine("====================================");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nERROR DURANTE LA DEMOSTRACIÓN:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
