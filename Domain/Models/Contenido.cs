namespace interfaces_practica.Domain.Models;

public abstract class Contenido
{
    // Propiedades class abstracta:
    public string Titulo { get; set; }
    public string Genero { get; set; }
    public TimeSpan Duracion { get; set; }
    public int Calificacion { get; set; }
}