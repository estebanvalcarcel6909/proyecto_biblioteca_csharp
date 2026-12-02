
using System;
using System.Collections.Generic;
using System.Linq;
using system_books.Models;
using system_books.Data;

class Program
{
    private static BibliotecaContext _context = null!;

    static void Main()
    {
        try
        {
            InicializarSistema();
            ShowMainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine("No fue posible iniciar el sistema.");
            Console.WriteLine("Detalle: " + ex.Message);
            Pause();
        }
    }

    // INICIALIZACIÓN DE SQLITE Y REPOSITORIOS
    static void InicializarSistema()
    {
        _context = new BibliotecaContext();
    }

    // MENÚ PRINCIPAL
    static void ShowMainMenu()
    {
        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("       SISTEMA DE GESTIÓN DE BIBLIOTECA");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Préstamos");
            Console.WriteLine("4. Búsquedas y reportes");
            Console.WriteLine("5. Información de persistencia");
            Console.WriteLine("6. Salir");
            Console.WriteLine("7. Pruebas de modelos");
            Console.WriteLine("==========================================");

            int opcion = ReadOption("Seleccione una opción: ", 1, 7);

            switch (opcion)
            {
                case 1:
                    ShowBooksMenu();
                    break;
                case 2:
                    ShowUsersMenu();
                    break;
                case 3:
                    ShowLoansMenu();
                    break;
                case 4:
                    ShowSearchReportsMenu();
                    break;
                case 5:
                    ShowPersistenceMenu();
                    break;
                case 6:
                    if (ConfirmExitAndSave())
                    {
                        continuar = false;
                    }
                    break;
                case 7:
                    ProbarModelos();
                    break;
            }
        }
    }

    // MÓDULO DE LIBROS
    static void ShowBooksMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("              MENÚ DE LIBROS");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Listar libros");
            Console.WriteLine("3. Ver detalle de libro");
            Console.WriteLine("4. Actualizar libro");
            Console.WriteLine("5. Eliminar libro");
            Console.WriteLine("0. Volver al menú principal");

            int opcion = ReadOption("Seleccione una opción: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    RegisterBook();
                    break;
                case 2:
                    ListBooksMenu();
                    break;
                case 3:
                    ViewBookDetail();
                    break;
                case 4:
                    UpdateBookMenu();
                    break;
                case 5:
                    DeleteBook();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void RegisterBook()
    {
        Console.Clear();
        Console.WriteLine("===== REGISTRAR LIBRO =====");

        try
        {
            Console.Write("Título: ");
            string titulo = ReadText();

            Console.Write("Autor: ");
            string autor = ReadText();

            Console.Write("ISBN: ");
            string isbn = ReadText();

            Console.Write("Año de publicación: ");
            int anio = ReadOption("Ingrese un año válido: ", 1, DateTime.Now.Year);

            Libro libro = new Libro(0, titulo, autor, isbn, anio);
            int id = _context.LibroService.AgregarLibro(libro);

            Console.WriteLine();
            Console.WriteLine("Libro registrado correctamente.");
            Console.WriteLine("ID asignado: " + id);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListBooksMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("===== LISTAR LIBROS =====");
            Console.WriteLine("1. Listar todos los libros");
            Console.WriteLine("2. Listar libros disponibles");
            Console.WriteLine("3. Listar libros prestados");
            Console.WriteLine("0. Volver");

            int opcion = ReadOption("Seleccione una opción: ", 0, 3);

            switch (opcion)
            {
                case 1:
                    ListBooksAll();
                    break;
                case 2:
                    ListBooksAvailable();
                    break;
                case 3:
                    ListBooksBorrowed();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void ListBooksAll()
    {
        Console.Clear();
        Console.WriteLine("===== TODOS LOS LIBROS =====");

        try
        {
            List<Libro> libros = _context.LibroService.ObtenerTodos();

            if (libros.Count == 0)
            {
                Console.WriteLine("No hay libros registrados.");
            }
            else
            {
                foreach (Libro libro in libros)
                    MostrarLibro(libro);
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListBooksAvailable()
    {
        Console.Clear();
        Console.WriteLine("===== LIBROS DISPONIBLES =====");

        try
        {
            List<Libro> libros = _context.LibroService.ObtenerTodos()
                .Where(l => l.Disponible)
                .ToList();

            MostrarLibros(libros);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListBooksBorrowed()
    {
        Console.Clear();
        Console.WriteLine("===== LIBROS PRESTADOS =====");

        try
        {
            List<Libro> libros = _context.LibroService.ObtenerTodos()
                .Where(l => !l.Disponible)
                .ToList();

            MostrarLibros(libros);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ViewBookDetail()
    {
        Console.Clear();
        Console.WriteLine("===== DETALLE DEL LIBRO =====");

        Console.Write("Ingrese el ID del libro: ");
        int id = ReadPositiveInt();

        try
        {
            Libro? libro = _context.LibroService.BuscarPorId(id);

            if (libro == null)
            {
                Console.WriteLine("No se encontró el libro.");
            }
            else
            {
                MostrarLibro(libro);
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void UpdateBookMenu()
    {
        Console.Clear();
        Console.WriteLine("===== ACTUALIZAR LIBRO =====");

        Console.Write("ID del libro: ");
        int id = ReadPositiveInt();

        try
        {
            Libro? libro = _context.LibroService.BuscarPorId(id);

            if (libro == null)
            {
                Console.WriteLine("No se encontró el libro.");
                Pause();
                return;
            }

            Console.WriteLine("Deje el campo vacío para conservar el valor actual.");

            Console.Write("Nuevo título (" + libro.Titulo + "): ");
            string titulo = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(titulo))
                libro.Titulo = titulo.Trim();

            Console.Write("Nuevo autor (" + libro.Autor + "): ");
            string autor = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(autor))
                libro.Autor = autor.Trim();

            Console.Write("Nuevo año (" + libro.AnioPublicacion + "): ");
            string entradaAnio = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(entradaAnio))
            {
                if (int.TryParse(entradaAnio, out int anio) &&
                    anio >= 1 && anio <= DateTime.Now.Year)
                {
                    libro.AnioPublicacion = anio;
                }
                else
                {
                    Console.WriteLine("El año ingresado no es válido.");
                    Pause();
                    return;
                }
            }

            bool actualizado = _context.LibroService.ActualizarLibro(libro);

            Console.WriteLine(actualizado
                ? "Libro actualizado correctamente."
                : "No se pudo actualizar el libro.");
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void DeleteBook()
    {
        Console.Clear();
        Console.WriteLine("===== ELIMINAR LIBRO =====");

        Console.Write("ID del libro: ");
        int id = ReadPositiveInt();

        try
        {
            Libro? libro = _context.LibroService.BuscarPorId(id);

            if (libro == null)
            {
                Console.WriteLine("No se encontró el libro.");
            }
            else if (!libro.Disponible)
            {
                Console.WriteLine("No se puede eliminar un libro que está prestado.");
            }
            else
            {
                Console.Write("¿Confirma la eliminación? (S/N): ");
                string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (respuesta == "S")
                {
                    bool eliminado = _context.LibroService.EliminarLibro(libro.ISBN);
                    Console.WriteLine(eliminado
                        ? "Libro eliminado correctamente."
                        : "No se pudo eliminar el libro.");
                }
                else
                {
                    Console.WriteLine("Operación cancelada.");
                }
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    // MÓDULO DE USUARIOS
    static void ShowUsersMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("             MENÚ DE USUARIOS");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Registrar usuario");
            Console.WriteLine("2. Listar usuarios");
            Console.WriteLine("3. Ver detalle de usuario");
            Console.WriteLine("4. Actualizar usuario");
            Console.WriteLine("5. Eliminar usuario");
            Console.WriteLine("0. Volver al menú principal");

            int opcion = ReadOption("Seleccione una opción: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    RegisterUser();
                    break;
                case 2:
                    ListUsers();
                    break;
                case 3:
                    ViewUserDetail();
                    break;
                case 4:
                    UpdateUserMenu();
                    break;
                case 5:
                    DeleteUser();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void RegisterUser()
    {
        Console.Clear();
        Console.WriteLine("===== REGISTRAR USUARIO =====");

        try
        {
            Console.Write("Nombre: ");
            string nombre = ReadText();

            Console.Write("Apellido: ");
            string apellido = ReadText();

            Console.Write("Correo: ");
            string correo = ReadText();

            Console.Write("Teléfono: ");
            string telefono = ReadText();

            Usuario usuario = new Usuario(
                0, nombre, apellido, correo, telefono
            );

            int id = _context.UsuarioService.AgregarUsuario(usuario);

            Console.WriteLine();
            Console.WriteLine("Usuario registrado correctamente.");
            Console.WriteLine("ID asignado: " + id);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListUsers()
    {
        Console.Clear();
        Console.WriteLine("===== USUARIOS REGISTRADOS =====");

        try
        {
            List<Usuario> usuarios = _context.UsuarioService.ObtenerTodos();

            if (usuarios.Count == 0)
            {
                Console.WriteLine("No hay usuarios registrados.");
            }
            else
            {
                foreach (Usuario usuario in usuarios)
                    MostrarUsuario(usuario);
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ViewUserDetail()
    {
        Console.Clear();
        Console.WriteLine("===== DETALLE DEL USUARIO =====");

        Console.Write("ID del usuario: ");
        int id = ReadPositiveInt();

        try
        {
            Usuario? usuario = _context.UsuarioService.BuscarPorId(id);

            if (usuario == null)
                Console.WriteLine("No se encontró el usuario.");
            else
                MostrarUsuario(usuario);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void UpdateUserMenu()
    {
        Console.Clear();
        Console.WriteLine("===== ACTUALIZAR USUARIO =====");

        Console.Write("ID del usuario: ");
        int id = ReadPositiveInt();

        try
        {
            Usuario? usuario = _context.UsuarioService.BuscarPorId(id);

            if (usuario == null)
            {
                Console.WriteLine("No se encontró el usuario.");
                Pause();
                return;
            }

            Console.WriteLine("Deje el campo vacío para conservar el valor actual.");

            Console.Write("Nuevo nombre (" + usuario.Nombre + "): ");
            string nombre = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(nombre))
                usuario.Nombre = nombre.Trim();

            Console.Write("Nuevo apellido (" + usuario.Apellido + "): ");
            string apellido = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(apellido))
                usuario.Apellido = apellido.Trim();

            Console.Write("Nuevo correo (" + usuario.Correo + "): ");
            string correo = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(correo))
                usuario.Correo = correo.Trim();

            Console.Write("Nuevo teléfono (" + usuario.Telefono + "): ");
            string telefono = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(telefono))
                usuario.Telefono = telefono.Trim();

            bool actualizado = _context.UsuarioService.ActualizarUsuario(usuario);

            Console.WriteLine(actualizado
                ? "Usuario actualizado correctamente."
                : "No se pudo actualizar el usuario.");
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void DeleteUser()
    {
        Console.Clear();
        Console.WriteLine("===== ELIMINAR USUARIO =====");

        Console.Write("ID del usuario: ");
        int id = ReadPositiveInt();

        try
        {
            Usuario? usuario = _context.UsuarioService.BuscarPorId(id);

            if (usuario == null)
            {
                Console.WriteLine("No se encontró el usuario.");
            }
            else
            {
                List<Prestamo> prestamosUsuario = _context.PrestamoService.ObtenerTodos().Where(p => p.Usuario.Id == id).ToList();
                bool tienePrestamosActivos = prestamosUsuario.Any(
                    p => p.Estado == EstadoPrestamo.Activo
                );

                if (tienePrestamosActivos)
                {
                    Console.WriteLine("No se puede eliminar: el usuario tiene préstamos activos.");
                }
                else
                {
                    Console.Write("¿Confirma la eliminación? (S/N): ");
                    string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

                    if (respuesta == "S")
                    {
                        bool eliminado = _context.UsuarioService.EliminarUsuario(id);
                        Console.WriteLine(eliminado
                            ? "Usuario eliminado correctamente."
                            : "No se pudo eliminar el usuario.");
                    }
                    else
                    {
                        Console.WriteLine("Operación cancelada.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    // MÓDULO DE PRÉSTAMOS
    static void ShowLoansMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("             MENÚ DE PRÉSTAMOS");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Crear préstamo");
            Console.WriteLine("2. Listar préstamos");
            Console.WriteLine("3. Ver detalle de préstamo");
            Console.WriteLine("4. Registrar devolución");
            Console.WriteLine("0. Volver al menú principal");

            int opcion = ReadOption("Seleccione una opción: ", 0, 4);

            switch (opcion)
            {
                case 1:
                    CreateLoan();
                    break;
                case 2:
                    ListLoansMenu();
                    break;
                case 3:
                    ViewLoanDetail();
                    break;
                case 4:
                    RegisterReturn();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void CreateLoan()
    {
        Console.Clear();
        Console.WriteLine("===== CREAR PRÉSTAMO =====");

        try
        {
            Console.Write("ID del libro: ");
            int libroId = ReadPositiveInt();

            Console.Write("ID del usuario: ");
            int usuarioId = ReadPositiveInt();

            Libro? libro = _context.LibroService.BuscarPorId(libroId);
            Usuario? usuario = _context.UsuarioService.BuscarPorId(usuarioId);

            if (libro == null)
            {
                Console.WriteLine("El libro no existe.");
            }
            else if (usuario == null)
            {
                Console.WriteLine("El usuario no existe.");
            }
            else if (!libro.Disponible)
            {
                Console.WriteLine("El libro no está disponible.");
            }
            else if (!usuario.Activo)
            {
                Console.WriteLine("El usuario está inactivo.");
            }
            else
            {
                Prestamo prestamo = new Prestamo(
                    0,
                    libro,
                    usuario,
                    DateTime.Now,
                    DateTime.Now.AddDays(14)
                );

                int id = _context.PrestamoService.AgregarPrestamo(prestamo);

                Console.WriteLine("Préstamo registrado correctamente.");
                Console.WriteLine("ID del préstamo: " + id);
                Console.WriteLine("Fecha límite: " +
                    prestamo.FechaVencimiento.ToString("dd/MM/yyyy"));
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListLoansMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("===== LISTAR PRÉSTAMOS =====");
            Console.WriteLine("1. Listar todos los préstamos");
            Console.WriteLine("2. Listar préstamos activos");
            Console.WriteLine("3. Listar préstamos cerrados");
            Console.WriteLine("0. Volver");

            int opcion = ReadOption("Seleccione una opción: ", 0, 3);

            switch (opcion)
            {
                case 1:
                    ListLoansAll();
                    break;
                case 2:
                    ListLoansActive();
                    break;
                case 3:
                    ListLoansClosed();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void ListLoansAll()
    {
        Console.Clear();
        Console.WriteLine("===== TODOS LOS PRÉSTAMOS =====");

        try
        {
            MostrarPrestamos(_context.PrestamoService.ObtenerTodos());
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListLoansActive()
    {
        Console.Clear();
        Console.WriteLine("===== PRÉSTAMOS ACTIVOS =====");

        try
        {
            MostrarPrestamos(_context.PrestamoService.BuscarPorEstado(EstadoPrestamo.Activo));
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ListLoansClosed()
    {
        Console.Clear();
        Console.WriteLine("===== PRÉSTAMOS DEVUELTOS =====");

        try
        {
            List<Prestamo> prestamos = _context.PrestamoService.ObtenerTodos()
                .Where(p => p.Estado == EstadoPrestamo.Devuelto)
                .ToList();

            MostrarPrestamos(prestamos);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ViewLoanDetail()
    {
        Console.Clear();
        Console.WriteLine("===== DETALLE DEL PRÉSTAMO =====");

        Console.Write("ID del préstamo: ");
        int id = ReadPositiveInt();

        try
        {
            Prestamo? prestamo = _context.PrestamoService.BuscarPorId(id);

            if (prestamo == null)
                Console.WriteLine("No se encontró el préstamo.");
            else
                MostrarPrestamo(prestamo);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void RegisterReturn()
    {
        Console.Clear();
        Console.WriteLine("===== REGISTRAR DEVOLUCIÓN =====");

        Console.Write("ID del préstamo: ");
        int id = ReadPositiveInt();

        try
        {
            bool devuelto = _context.PrestamoService.DevolverPrestamo(id);

            Console.WriteLine(devuelto
                ? "Devolución registrada correctamente."
                : "No se pudo registrar la devolución. Verifique el ID y el estado del préstamo.");
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    // MÓDULO DE BÚSQUEDAS Y REPORTES
    static void ShowSearchReportsMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("          BÚSQUEDAS Y REPORTES");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Buscar libro");
            Console.WriteLine("2. Buscar usuario");
            Console.WriteLine("3. Reportes");
            Console.WriteLine("0. Volver al menú principal");

            int opcion = ReadOption("Seleccione una opción: ", 0, 3);

            switch (opcion)
            {
                case 1:
                    SearchBook();
                    break;
                case 2:
                    SearchUser();
                    break;
                case 3:
                    ReportsMenu();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void SearchBook()
    {
        Console.Clear();
        Console.WriteLine("===== BUSCAR LIBRO =====");
        Console.Write("Ingrese título, autor o ISBN: ");
        string criterio = ReadText();

        try
        {
            List<Libro> resultados = _context.LibroService.Buscar(criterio);
            MostrarLibros(resultados);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void SearchUser()
    {
        Console.Clear();
        Console.WriteLine("===== BUSCAR USUARIO =====");
        Console.Write("Ingrese nombre, apellido o correo: ");
        string criterio = ReadText();

        try
        {
            List<Usuario> resultados = _context.UsuarioService.Buscar(criterio);

            if (resultados.Count == 0)
                Console.WriteLine("No se encontraron usuarios.");

            foreach (Usuario usuario in resultados)
                MostrarUsuario(usuario);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ReportsMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ DE REPORTES =====");
            Console.WriteLine("1. Reporte por usuario");
            Console.WriteLine("2. Reporte por libro");
            Console.WriteLine("3. Reporte de préstamos vencidos");
            Console.WriteLine("4. Resumen general");
            Console.WriteLine("0. Volver");

            int opcion = ReadOption("Seleccione una opción: ", 0, 4);

            switch (opcion)
            {
                case 1:
                    ReportByUser();
                    break;
                case 2:
                    ReportByBook();
                    break;
                case 3:
                    ReportOverdue();
                    break;
                case 4:
                    ReportSummary();
                    break;
                case 0:
                    volver = true;
                    break;
            }
        }
    }

    static void ReportByUser()
    {
        Console.Clear();
        Console.WriteLine("===== REPORTE POR USUARIO =====");

        Console.Write("ID del usuario: ");
        int id = ReadPositiveInt();

        try
        {
            Usuario? usuario = _context.UsuarioService.BuscarPorId(id);

            if (usuario == null)
            {
                Console.WriteLine("No se encontró el usuario.");
            }
            else
            {
                MostrarUsuario(usuario);
                MostrarPrestamos(_context.PrestamoService.ObtenerTodos().Where(p => p.Usuario.Id == id).ToList());
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ReportByBook()
    {
        Console.Clear();
        Console.WriteLine("===== REPORTE POR LIBRO =====");

        Console.Write("ID del libro: ");
        int id = ReadPositiveInt();

        try
        {
            Libro? libro = _context.LibroService.BuscarPorId(id);

            if (libro == null)
            {
                Console.WriteLine("No se encontró el libro.");
            }
            else
            {
                MostrarLibro(libro);
                MostrarPrestamos(_context.PrestamoService.ObtenerTodos().Where(p => p.Libro.Id == id).ToList());
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ReportOverdue()
    {
        Console.Clear();
        Console.WriteLine("===== PRÉSTAMOS VENCIDOS =====");

        try
        {
            List<Prestamo> vencidos = _context.PrestamoService.BuscarVencidos();

            MostrarPrestamos(vencidos);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    static void ReportSummary()
    {
        Console.Clear();
        Console.WriteLine("===== RESUMEN GENERAL =====");

        try
        {
            Console.WriteLine("Total de libros: " +
                _context.LibroService.ObtenerTotalLibros());
            Console.WriteLine("Libros disponibles: " +
                _context.LibroService.ObtenerLibrosDisponibles());
            Console.WriteLine("Libros prestados: " +
                _context.LibroService.ObtenerLibrosPrestados());

            Console.WriteLine();
            Console.WriteLine("Total de usuarios: " +
                _context.UsuarioService.ObtenerTotalUsuarios());
            Console.WriteLine("Usuarios activos: " +
                _context.UsuarioService.ObtenerUsuariosActivos());
            Console.WriteLine("Usuarios inactivos: " +
                _context.UsuarioService.ObtenerUsuariosInactivos());

            Console.WriteLine();
            Console.WriteLine("Total de préstamos: " +
                _context.PrestamoService.ObtenerTotalPrestamos());
            Console.WriteLine("Préstamos activos: " +
                _context.PrestamoService.ObtenerPrestamosActivos());
            Console.WriteLine("Préstamos devueltos: " +
                _context.PrestamoService.ObtenerPrestamosDevueltos());
            Console.WriteLine("Préstamos vencidos: " +
                _context.PrestamoService.ObtenerPrestamosVencidos());
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }

        Pause();
    }

    // PERSISTENCIA SQLITE
    static void ShowPersistenceMenu()
    {
        Console.Clear();
        Console.WriteLine("===== PERSISTENCIA DE DATOS =====");
        Console.WriteLine("La aplicación utiliza SQLite.");
        Console.WriteLine("Los registros se guardan automáticamente al realizar");
        Console.WriteLine("operaciones de inserción, actualización o eliminación.");
        Console.WriteLine();
        Console.WriteLine("La base de datos se encuentra en la carpeta local");
        Console.WriteLine("de datos de la aplicación, dentro de SystemBooks.");
        Console.WriteLine();
        Console.WriteLine("No es necesario ejecutar una opción manual de guardar");
        Console.WriteLine("o cargar: los datos permanecen almacenados al cerrar");
        Console.WriteLine("y volver a iniciar el programa.");

        Pause();
    }

    // PRUEBAS DE LOS MODELOS
    static void ProbarModelos()
    {
        Console.Clear();
        Console.WriteLine("==========================================");
        Console.WriteLine("          PRUEBAS DE MODELOS");
        Console.WriteLine("==========================================");

        Libro libro = new Libro(
            1,
            "Cien años de soledad",
            "Gabriel García Márquez",
            "978-0307474728",
            1967
        );

        Usuario usuario = new Usuario(
            1,
            "Ana",
            "Gómez",
            "ana@gmail.com",
            "3001234567"
        );

        Prestamo prestamo = new Prestamo(
            1,
            libro,
            usuario,
            DateTime.Now.AddDays(-20),
            DateTime.Now.AddDays(-5)
        );

        Console.WriteLine();
        Console.WriteLine("========== LIBRO ==========");
        Console.WriteLine(libro.ResumenCorto());
        Console.WriteLine(libro.DetalleCompleto());

        Console.WriteLine();
        Console.WriteLine("========== USUARIO ==========");
        Console.WriteLine(usuario.ResumenCorto());
        Console.WriteLine(usuario.DetalleCompleto());

        Console.WriteLine();
        Console.WriteLine("========== PRÉSTAMO ==========");
        Console.WriteLine(prestamo.ResumenCorto());
        Console.WriteLine(prestamo.DetalleCompleto());

        Console.WriteLine();
        Console.WriteLine("¿El préstamo está vencido?: " +
            (prestamo.EstaVencido() ? "Sí" : "No"));

        Console.WriteLine("Días transcurridos: " +
            prestamo.DiasTranscurridos());

        Console.WriteLine();
        Console.WriteLine("Pruebas de los modelos finalizadas.");

        Pause();
    }

    // CONFIRMACIÓN DE SALIDA
    static bool ConfirmExitAndSave()
    {
        Console.Write("¿Desea salir del sistema? (S/N): ");
        string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (respuesta == "S")
        {
            Console.WriteLine("Los cambios ya están almacenados en SQLite.");
            Console.WriteLine("Saliendo del sistema de biblioteca.");
            return true;
        }

        Console.WriteLine("Regresando al menú principal.");
        Pause();
        return false;
    }

    // MÉTODOS AUXILIARES PARA MOSTRAR INFORMACIÓN
    static void MostrarLibro(Libro libro)
    {
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("ID: " + libro.Id);
        Console.WriteLine("Título: " + libro.Titulo);
        Console.WriteLine("Autor: " + libro.Autor);
        Console.WriteLine("ISBN: " + libro.ISBN);
        Console.WriteLine("Año: " + libro.AnioPublicacion);
        Console.WriteLine("Disponible: " +
            (libro.Disponible ? "Sí" : "No"));
    }

    static void MostrarLibros(List<Libro> libros)
    {
        if (libros.Count == 0)
        {
            Console.WriteLine("No se encontraron libros.");
            return;
        }

        foreach (Libro libro in libros)
            MostrarLibro(libro);
    }

    static void MostrarUsuario(Usuario usuario)
    {
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("ID: " + usuario.Id);
        Console.WriteLine("Nombre: " + usuario.Nombre + " " + usuario.Apellido);
        Console.WriteLine("Correo: " + usuario.Correo);
        Console.WriteLine("Teléfono: " + usuario.Telefono);
        Console.WriteLine("Activo: " + (usuario.Activo ? "Sí" : "No"));
    }

    static void MostrarPrestamo(Prestamo prestamo)
    {
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("ID del préstamo: " + prestamo.Id);
        Console.WriteLine("Libro: " + prestamo.Libro.Titulo);
        Console.WriteLine("Usuario: " +
            prestamo.Usuario.Nombre + " " + prestamo.Usuario.Apellido);
        Console.WriteLine("Fecha del préstamo: " +
            prestamo.FechaPrestamo.ToString("dd/MM/yyyy"));
        Console.WriteLine("Fecha límite: " +
            prestamo.FechaVencimiento.ToString("dd/MM/yyyy"));
        Console.WriteLine("Estado: " + prestamo.Estado);
    }

    static void MostrarPrestamos(List<Prestamo> prestamos)
    {
        if (prestamos.Count == 0)
        {
            Console.WriteLine("No se encontraron préstamos.");
            return;
        }

        foreach (Prestamo prestamo in prestamos)
            MostrarPrestamo(prestamo);
    }

    // VALIDACIONES DE ENTRADA
    static int ReadOption(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out int opcion) &&
                opcion >= minimo && opcion <= maximo)
            {
                return opcion;
            }

            Console.WriteLine("Entrada no válida. Intente nuevamente.");
        }
    }

    static int ReadPositiveInt()
    {
        while (true)
        {
            Console.Write("Ingrese un número entero positivo: ");
            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out int numero) && numero > 0)
                return numero;

            Console.WriteLine("El valor ingresado no es válido.");
        }
    }

    static string ReadText()
    {
        while (true)
        {
            string texto = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(texto))
                return texto;

            Console.Write("Este campo es obligatorio. Intente nuevamente: ");
        }
    }

    static void MostrarError(Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine("Ocurrió un error al realizar la operación.");
        Console.WriteLine("Detalle: " + ex.Message);
    }

    // PAUSA
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }
}
