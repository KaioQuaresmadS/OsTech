using Microsoft.EntityFrameworkCore;
using OsTech.Domain.Entities;


namespace OsTech.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<Equipamento> Equipamentos { get; set; } = null!;
    public DbSet<OrdemServico> OrdemServico { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(c => c.Id)
                  .ValueGeneratedNever();

            entity.Property(c => c.Nome)
                  .IsRequired()
                  .HasMaxLength(150);
        });

        modelBuilder.Entity<Equipamento>(entity =>
        {
            entity.Property(e => e.Id)
                  .ValueGeneratedNever();

            entity.Property(e => e.Tipo)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(e => e.Marca)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(e => e.Modelo)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasOne(e => e.Cliente)
                  .WithMany(c => c.Equipamentos)
                  .HasForeignKey(e => e.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrdemServico>(entity =>
        {
            entity.Property(o => o.Id)
                  .ValueGeneratedNever();

            entity.Property(o => o.DescricaoProblema)
                  .IsRequired()
                  .HasMaxLength(500);

            entity.Property(o => o.ValorServico)
                  .HasColumnType("decimal(18,2)");

            entity.HasOne(o => o.Cliente)
                  .WithMany(c => c.OrdensServico)
                  .HasForeignKey(o => o.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Equipamento)
                  .WithMany(e => e.OrdensServico)
                  .HasForeignKey(o => o.EquipamentoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
