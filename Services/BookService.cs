using crudapi.Data;
using crudapi.Interfaces;
using crudapi.Models;
using crudapi.Response;
using Microsoft.EntityFrameworkCore;

namespace crudapi.Services;

public class BookService : IBooksService
{
    private PostgresDbcontext _context { get; } 

    public BookService(PostgresDbcontext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Book>> GetALl()
    {
        try
        {
            var books = await _context.Books.ToListAsync();
            return books; 
        }
        catch (Exception e)
        {
            throw; 
        }
    }

    public async Task<Book> Create(Book book)
    {
        try
        {
            _context.Books.Add(book);
            var result = await _context.SaveChangesAsync();
            if (result > 0) return book;
            else
            {
                throw new Exception("No se pudo guardar en la base de datos");
            }
        }
        catch (Exception e)
        {
            throw; 
        }
        
    }

    public async Task<Book> Update(Book book)
    {
        throw new NotImplementedException();
    }

    public async Task<Book> Delete(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Book> Read(int id)
    {
        throw new NotImplementedException();
    }
}