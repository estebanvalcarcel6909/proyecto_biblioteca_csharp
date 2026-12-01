using system_books.Models;

namespace system_books.Repositories
{
    public interface IPrestamoRepository
    {
        int Add(Prestamo prestamo);
        Prestamo? GetById(int id);
        List<Prestamo> GetAll();
        List<Prestamo> GetByUsuario(int usuarioId);
        List<Prestamo> GetByLibro(int libroId);
        List<Prestamo> GetPrestamosActivos();
        bool Update(Prestamo prestamo);
        int Count();
        int CountActivos();
    }
}