using interfaces_practica.Domain.Models;
using Microsoft.EntityFrameworkCore;


namespace interfaces_practica.Data;

public class AppDbContext : DbContext
{
    // Para crear las Tablas en la BD:
    public DbSet<Pelicula> peliculasTb { get; set; }
    public DbSet<Serie>seriesTb { get; set; }
    public DbSet<Episodio> episodiosTb { get; set; }

    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Creamos la cadena de conexion solo para no repetir su escritura dos veces
        string cadenaConexionBd = "server=localhost;database=netflix_riwi;user=root;password=Qwe.123*";
        
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                connectionString: cadenaConexionBd,
                MySqlServerVersion.AutoDetect(cadenaConexionBd)
            );
        }
    }
}

// Instalamos (todos en la version 9.0.9):
    // 1) Microsoft.EntityFrameworkCore
    // 2) Microsoft.EntityFrameworkCore.Design
    // 3) Pomelo.EntityFrameworkCore.MySql
    
// Ejecutamos en terminal:
    // 1) dotnet ef migrations add InitialCreate
    // 2) dotnet ef database update