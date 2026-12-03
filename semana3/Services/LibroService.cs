using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using semana3.Models;
using semana3.Repositories;

namespace semana3.Services;

public class LibroService : ILibroService
{
    private readonly ILibroRepository _libroRepository;
    private readonly IDistributedCache _cache;

    public LibroService(ILibroRepository libroRepository, IDistributedCache cache)
    {
        _libroRepository = libroRepository;
        _cache = cache;
    }
    
    public async Task<List<Libro>> GetAll()
    {
        // Paso 1. Verificar que el dato exista en caché - Redis
        var datosCache = await _cache.GetStringAsync("libros:todos");
        // Paso 2.1. Si existe en memoria -> devolverlo
        if (datosCache != null)
        {
            return JsonSerializer.Deserialize<List<Libro>>(datosCache);
        }
        // Paso 2.2. Si no existe en memoria -> Pedirlo a la BD
        var libros = _libroRepository.GetAll();
        // Paso 3. Guardarlo en memoria
        var datoSerializado = JsonSerializer.Serialize(libros);
        await _cache.SetStringAsync("libros:todos", datoSerializado, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });
        // Paso 4. Retornar el dato 
        return libros;
    }

    public Libro Save(Libro libro)
    {
        return _libroRepository.Save(libro);
    }

    public async Task<Libro> GetById(int id)
    {
        // Paso 1. Verificar que el dato exista en caché - Redis
        var datosCache = await _cache.GetStringAsync($"libros:{id}");
        // Paso 2.1. Si existe en memoria -> devolverlo
        if (datosCache != null)
        {
            return JsonSerializer.Deserialize<Libro>(datosCache);
        }
        // Paso 2.2. Si no existe en memoria -> Pedirlo a la BD
        var libro = _libroRepository.GetById(id);
        // Paso 3. Guardarlo en memoria
        var datoSerializado = JsonSerializer.Serialize(libro);
        await _cache.SetStringAsync($"libros:{id}", datoSerializado, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });
        // Paso 4. Retornar el dato 
        return libro;
    }
}