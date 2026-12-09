using CheckInApi.Modelos;
using Microsoft.EntityFrameworkCore;
public class CheckInDbContext : DbContext
{
     public CheckInDbContext(DbContextOptions<CheckInDbContext> options) : base(options) { }

    public DbSet<Pasajero> Pasajeros => Set<Pasajero>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pasajero>(pasajero =>
        {
            pasajero.ToTable("Pasajeros");

            // Clave primaria: SQLite la genera automáticamente (autoincremental).
            pasajero.HasKey(p => p.Id);

            pasajero.Property(p => p.Nombre).IsRequired();
            pasajero.Property(p => p.Documento).IsRequired();

            // No puede haber dos pasajeros con el mismo documento.
            pasajero.HasIndex(p => p.Documento).IsUnique();

            // Pasaje no tiene identidad propia: es parte del pasajero.
            // Con ToTable se guarda en su propia tabla "Pasajes", relacionada 1 a 1
            // con Pasajeros: la columna PasajeroId es a la vez clave primaria de
            // Pasajes y clave foránea hacia Pasajeros.Id (borrado en cascada).
            pasajero.OwnsOne(p => p.Pasaje, pasaje =>
            {
                pasaje.ToTable("Pasajes");
                pasaje.WithOwner().HasForeignKey("PasajeroId");

                // Las propiedades de Pasaje son de solo lectura (sin set),
                // por eso hay que declararlas explícitamente. EF usa los campos
                // privados (_tipoVuelo, etc.) para cargarlas desde la base.
                pasaje.Property(x => x.TipoVuelo).HasColumnName("TipoVuelo");
                pasaje.Property(x => x.TipoTarifa).HasColumnName("TipoTarifa");
                pasaje.Property(x => x.NroVuelo).HasColumnName("NroVuelo");
            });

            // Equipajes se persisten como una colección propia del pasajero (1 a N)
            // en su propia tabla. Los ids son consecutivos POR pasajero, así que la clave
            // primaria es compuesta: (PasajeroId, Id). EF maneja la FK PasajeroId.
            pasajero.OwnsMany(p => p.Equipajes, equipaje =>
            {
                equipaje.ToTable("Equipajes");
                equipaje.WithOwner().HasForeignKey("PasajeroId");
                equipaje.HasKey("PasajeroId", nameof(Equipaje.Id));
                equipaje.Property(e => e.Id).ValueGeneratedNever();
                // El peso usa un backing field (_pesoKg) y no tiene setter público compatible
                // con el acceso usado por la validación del dominio, así que se mapea explícitamente.
                equipaje.Property(e => e.PesoKg).HasColumnName("PesoKg").IsRequired();
            });

            // Permite que EF lea/escriba la colección respaldada por el campo privado _equipajes.
            pasajero.Navigation(p => p.Equipajes).UsePropertyAccessMode(PropertyAccessMode.Field);
        });
    }


}
