using System.ComponentModel.DataAnnotations;

namespace crudapi.Models;

public class Book
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int Precio { get; set; }
    public DateTime? Fecha_creacion { get; set; }  
}