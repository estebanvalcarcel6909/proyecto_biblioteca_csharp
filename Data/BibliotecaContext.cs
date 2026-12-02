
using system_books.Repositories;
using system_books.Services;

namespace system_books.Data
{
    public class BibliotecaContext
    {
        public Database Database { get; }

        public LibroService LibroService { get; }

        public UsuarioService UsuarioService { get; }

        public PrestamoService PrestamoService { get; }

        public BibliotecaContext()
        {
            Database = new Database();

            Database.Initialize();

            ILibroRepository libroRepository =
                new LibroRepository(Database);

            IUsuarioRepository usuarioRepository =
                new UsuarioRepository(Database);

            IPrestamoRepository prestamoRepository =
                new PrestamoRepository(Database);

            LibroService = new LibroService(libroRepository);

            UsuarioService = new UsuarioService(usuarioRepository);

            PrestamoService = new PrestamoService(prestamoRepository);
        }
    }
}
