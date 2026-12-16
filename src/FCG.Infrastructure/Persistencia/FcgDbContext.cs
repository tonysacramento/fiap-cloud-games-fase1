using FCG.Domain.Bibliotecas;
using FCG.Domain.Jogos;
using FCG.Domain.Promocoes;
using FCG.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Persistencia;

/// <summary>
/// Ponte entre os agregados do domínio e as tabelas do SQL Server.
/// Cada agregado tem a sua configuração na pasta Configuracoes.
/// </summary>
public class FcgDbContext : DbContext
{
    public FcgDbContext(DbContextOptions<FcgDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Biblioteca> Bibliotecas => Set<Biblioteca>();
    public DbSet<Jogo> Jogos => Set<Jogo>();
    public DbSet<Promocao> Promocoes => Set<Promocao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FcgDbContext).Assembly);
}
