namespace interfaces_practica.Domain.Models;

public class Episodio : Serie
{
    public string DescipcionEpisodio { get; set; }
    public bool AptoMenores { get; set; }
    
    //FK
    public int IdSerie { get; set; }
    public Serie Serie;             // Para establecer la conexion entre Serie y Episodio.
}