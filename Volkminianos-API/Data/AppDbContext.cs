using VolkminianosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace VolkminianosAPI.Context;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
    }

    public DbSet<Usuario>? Usuarios { get; set; }
    public DbSet<Tarifa>? Tarifas { get; set; }
    public DbSet<Bairro>? Bairros { get; set; }
    public DbSet<Ponto>? Pontos { get; set; }
    public DbSet<PontoFavorito>? PontosFavoritos { get; set; }
    public DbSet<RotaFavorita>? RotasFavoritas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ponto>()
            .HasOne(p => p.Bairro)
            .WithMany(b => b.Pontos)
            .HasForeignKey(p => p.BairroId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Tarifa>()
            .HasOne(t => t.BairroA)
            .WithMany()
            .HasForeignKey(t => t.BairroAId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Tarifa>()
            .HasOne(t => t.BairroB)
            .WithMany()
            .HasForeignKey(t => t.BairroBId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices únicos: o banco passa a garantir o que os services já checam,
        // evitando duplicados mesmo com duas requisições simultâneas.
        modelBuilder.Entity<Bairro>()
            .HasIndex(b => b.Nome)
            .IsUnique();

        modelBuilder.Entity<Ponto>()
            .HasIndex(p => p.Nome)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Uma única tarifa por par de bairros (o par é guardado sempre ordenado: A <= B).
        modelBuilder.Entity<Tarifa>()
            .HasIndex(t => new { t.BairroAId, t.BairroBId })
            .IsUnique();

        // Favoritos: se o usuário ou o ponto for apagado, os favoritos ligados a eles somem junto.
        modelBuilder.Entity<PontoFavorito>()
            .HasOne(f => f.Usuario)
            .WithMany()
            .HasForeignKey(f => f.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PontoFavorito>()
            .HasOne(f => f.Ponto)
            .WithMany()
            .HasForeignKey(f => f.PontoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um usuário não favorita o mesmo ponto duas vezes.
        modelBuilder.Entity<PontoFavorito>()
            .HasIndex(f => new { f.UsuarioId, f.PontoId })
            .IsUnique();

        modelBuilder.Entity<RotaFavorita>()
            .HasOne(r => r.Usuario)
            .WithMany()
            .HasForeignKey(r => r.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RotaFavorita>()
            .HasOne(r => r.Origem)
            .WithMany()
            .HasForeignKey(r => r.OrigemPontoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RotaFavorita>()
            .HasOne(r => r.Destino)
            .WithMany()
            .HasForeignKey(r => r.DestinoPontoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um usuário não repete a mesma rota (origem -> destino).
        modelBuilder.Entity<RotaFavorita>()
            .HasIndex(r => new { r.UsuarioId, r.OrigemPontoId, r.DestinoPontoId })
            .IsUnique();
    }
}
