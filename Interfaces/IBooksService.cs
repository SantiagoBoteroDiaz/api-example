using crudapi.Models;
using crudapi.Response;

namespace crudapi.Interfaces;

public interface IBooksService
{
    Task<IEnumerable<Book>> GetALl(); 
    Task<Book> Create(Book book); 
    Task<Book> Update(Book book); 
    Task<Book> Delete(int id); 
    Task<Book> Read(int id); 
}