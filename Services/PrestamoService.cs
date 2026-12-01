
using system_books.Models;
using system_books.Repositories;

namespace system_books.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepository;

        public PrestamoService(IPrestamoRepository prestamoRepository)
        {
            _prestamoRepository = prestamoRepository;
        }

        // Agregar un préstamo
        public void AgregarPrestamo(Prestamo prestamo)
        {
            _prestamoRepository.Add(prestamo);
        }

        // Eliminar un préstamo por su ID
        public bool EliminarPrestamo(int id)
        {
            Prestamo? prestamo = BuscarPorId(id);

            if (prestamo != null)
            {
                // La interfaz actual no incluye Delete.
                // Se implementará cuando definamos la operación correspondiente.
                throw new NotSupportedException(
                    "La eliminación de préstamos todavía no está implementada en el repositorio.");
            }

            return false;
        }

        // Obtener todos los préstamos
        public List<Prestamo> ObtenerTodos()
        {
            return _prestamoRepository.GetAll();
        }

        // Buscar préstamo por ID
        public Prestamo? BuscarPorId(int id)
        {
            return _prestamoRepository.GetById(id);
        }

        // Buscar préstamos por estado
        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            return _prestamoRepository.GetAll()
                .Where(prestamo => prestamo.Estado == estado)
                .ToList();
        }

        // Buscar préstamos vencidos
        public List<Prestamo> BuscarVencidos()
        {
            return _prestamoRepository.GetAll()
                .Where(prestamo => prestamo.EstaVencido())
                .ToList();
        }

        // Ordenar préstamos por fecha de vencimiento
        public List<Prestamo> OrdenarPorFechaVencimiento()
        {
            return _prestamoRepository.GetAll()
                .OrderBy(prestamo => prestamo.FechaVencimiento)
                .ToList();
        }

        // KPI: cantidad total de préstamos
        public int ObtenerTotalPrestamos()
        {
            return _prestamoRepository.Count();
        }

        // KPI: cantidad de préstamos activos
        public int ObtenerPrestamosActivos()
        {
            return _prestamoRepository.CountActivos();
        }

        // KPI: cantidad de préstamos vencidos
        public int ObtenerPrestamosVencidos()
        {
            return _prestamoRepository.GetAll()
                .Count(prestamo =>
                    prestamo.Estado == EstadoPrestamo.Vencido ||
                    prestamo.EstaVencido());
        }

        // KPI: cantidad de préstamos devueltos
        public int ObtenerPrestamosDevueltos()
        {
            return _prestamoRepository.GetAll()
                .Count(prestamo =>
                    prestamo.Estado == EstadoPrestamo.Devuelto);
        }

        // KPI: promedio de días de préstamo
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
