using semana3.Models;

namespace semana3.Services;

public interface ILibroService
{
    Task<List<Libro>> GetAll();
    Libro Save(Libro libro);
    Task<Libro> GetById(int id);
}