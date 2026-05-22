using crudapi.Interfaces;
using crudapi.Models;
using crudapi.Response;
using crudapi.Services;
using Microsoft.AspNetCore.Mvc;

namespace crudapi.Controllers;

[ApiController]
[Route("[controller]")]
public class BookController : ControllerBase
{
    private readonly IBooksService _bookService;
    
    public BookController(IBooksService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult<SystemResponse<IEnumerable<Book>>>> Get()
    {
        try
        {
            var books = await _bookService.GetALl();
            
            if (!books.Any())
            {
                return Ok(new SystemResponse<IEnumerable<Book>>
                {
                    Success = true,
                    Message = "No se encontraron libros en la base de datos.",
                });
            }
            
            return Ok(new SystemResponse<IEnumerable<Book>>
            {
                Success = true,
                Message = "Libros obtenidos con éxito.",
                Data = books
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new SystemResponse<IEnumerable<Book>>
            {
                Success = false,
                Message = $"Hubo un problema al obtener los libros: {e.Message}"
            }); 
        }
    }

    [HttpPost("New")]
    public async Task<ActionResult<SystemResponse<Book>>> Post([FromBody] Book book)
    {
        try
        {
            var newBook = await _bookService.Create(book);
            
            return Ok(new SystemResponse<Book>
                {
                    Success = true,
                    Message = "Libro guardado correctamente.",
                    Data = newBook
                }
            );
        }
        catch (Exception e)
        {
            return StatusCode(500, new SystemResponse<Book>
            {
                Success = false,
                Message = e.Message
            }); 
        }
    }
}
