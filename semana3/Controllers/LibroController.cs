using Microsoft.AspNetCore.Mvc;
using semana3.Models;
using semana3.Services;

namespace semana3.Controllers;

[ApiController]
[Route("[controller]")]
public class LibroController : ControllerBase
{
    private readonly ILibroService _libroService;

    public LibroController(ILibroService libroService)
    {
        _libroService = libroService;
    }

    [HttpGet]
    public async Task<IEnumerable<Libro>> Get()
    {
        var libros = await _libroService.GetAll();
        return libros;
    }

    [HttpPost]
    public Libro Post([FromBody] Libro libro)
    {
        return _libroService.Save(libro);
    }

    [HttpGet("{id}")]
    public async Task<Libro> Get([FromRoute] int id)
    {
        return await _libroService.GetById(id);
    }
}