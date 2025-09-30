using System.ComponentModel.DataAnnotations;
namespace interfaces_practica.Domain.Models;

public class Pelicula: Contenido
{
    [Key]       // Para establecerle un nombre diferente a solo 'Id' en la creacion de la tabla
    public int Id_Pelicula { get; set; }
    public bool Nominada { get; set; }
}