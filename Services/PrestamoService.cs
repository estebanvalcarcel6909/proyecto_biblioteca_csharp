
using system_books.Models;
using system_books.Repositories;

namespace system_books.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepository;

        public PrestamoService(IPrestamoRepository prestamoRepository)
        {
            ArgumentNullException.ThrowIfNull(prestamoRepository);
            _prestamoRepository = prestamoRepository;
        }

        // Registrar un préstamo mediante el repositorio y su transacción.
        public int AgregarPrestamo(Prestamo prestamo)
        {
            ArgumentNullException.ThrowIfNull(prestamo);

            if (prestamo.Libro == null || prestamo.Libro.Id <= 0)
            {
                throw new ArgumentException(
                    "Debe seleccionar un libro válido.");
            }

            if (prestamo.Usuario == null || prestamo.Usuario.Id <= 0)
            {
                throw new ArgumentException(
                    "Debe seleccionar un usuario válido.");
            }

            if (prestamo.FechaVencimiento.Date <
                prestamo.FechaPrestamo.Date)
            {
                throw new ArgumentException(
                    "La fecha de vencimiento no puede ser anterior a la fecha del préstamo.");
            }

            return _prestamoRepository.RegistrarPrestamo(prestamo);
        }

        // Registrar una devolución mediante el repositorio y su transacción.
        public bool DevolverPrestamo(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El ID del préstamo debe ser válido.");
            }

            return _prestamoRepository.RegistrarDevolucion(id);
        }

        // No se permite eliminar préstamos para conservar el historial.
        public bool EliminarPrestamo(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El ID del préstamo debe ser válido.");
            }

            Prestamo? prestamo = BuscarPorId(id);

            if (prestamo == null)
            {
                return false;
            }

            throw new NotSupportedException(
                "No se permite eliminar préstamos desde el servicio.");
        }

        // Obtener todos los préstamos.
        public List<Prestamo> ObtenerTodos()
        {
            return _prestamoRepository.GetAll();
        }

        // Buscar préstamo por ID.
        public Prestamo? BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El ID del préstamo debe ser válido.");
            }

            return _prestamoRepository.GetById(id);
        }

        // Buscar préstamos por estado.
        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            return _prestamoRepository.GetAll()
                .Where(prestamo => prestamo.Estado == estado)
                .ToList();
        }

        // Buscar préstamos vencidos.
        public List<Prestamo> BuscarVencidos()
        {
            return _prestamoRepository.GetAll()
                .Where(prestamo => prestamo.EstaVencido())
                .ToList();
        }

        // Ordenar préstamos por fecha de vencimiento.
        public List<Prestamo> OrdenarPorFechaVencimiento()
        {
            return _prestamoRepository.GetAll()
                .OrderBy(prestamo => prestamo.FechaVencimiento)
                .ToList();
        }

        // KPI: cantidad total de préstamos.
        public int ObtenerTotalPrestamos()
        {
            return _prestamoRepository.Count();
        }

        // KPI: cantidad de préstamos activos.
        public int ObtenerPrestamosActivos()
        {
            return _prestamoRepository.CountActivos();
        }

        // KPI: cantidad de préstamos vencidos.
        public int ObtenerPrestamosVencidos()
        {
            return _prestamoRepository.GetAll()
                .Count(prestamo =>
                    prestamo.Estado == EstadoPrestamo.Vencido ||
                    prestamo.EstaVencido());
        }

        // KPI: cantidad de préstamos devueltos.
        public int ObtenerPrestamosDevueltos()
        {
            return _prestamoRepository.GetAll()
                .Count(prestamo =>
                    prestamo.Estado == EstadoPrestamo.Devuelto);
        }

        // KPI: promedio de días de préstamo.
        public double ObtenerPromedioDiasPrestamo()
        {
            List<Prestamo> prestamos = _prestamoRepository.GetAll();

            if (prestamos.Count == 0)
            {
                return 0;
            }

            double totalDias = prestamos.Average(prestamo =>
            {
                DateTime fechaFinal =
                    prestamo.FechaDevolucion ?? DateTime.Now;

                return (fechaFinal.Date -
                        prestamo.FechaPrestamo.Date).TotalDays;
            });

            return Math.Round(totalDias, 2);
        }
    }
}
