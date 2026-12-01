
using system_books.Models;

namespace system_books.Repositories
{
    public interface IPrestamoRepository
    {
        // Registrar un préstamo y actualizar la disponibilidad del libro
        int RegistrarPrestamo(Prestamo prestamo);

        // Registrar la devolución y actualizar la disponibilidad del libro
        bool RegistrarDevolucion(int prestamoId);

        // Operaciones de consulta
        int Add(Prestamo prestamo);
        Prestamo? GetById(int id);
        List<Prestamo> GetAll();
        List<Prestamo> GetByUsuario(int usuarioId);
        List<Prestamo> GetByLibro(int libroId);
        List<Prestamo> GetPrestamosActivos();

        // Actualización y estadísticas
        bool Update(Prestamo prestamo);
        int Count();
        int CountActivos();
    }
}
