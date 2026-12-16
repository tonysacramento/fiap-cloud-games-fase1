using FCG.Domain.Jogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Persistencia.Configuracoes;

/// <summary>Tabela Jogos (contexto Loja).</summary>
internal class JogoConfiguracao : IEntityTypeConfiguration<Jogo>
{
    public void Configure(EntityTypeBuilder<Jogo> builder)
    {
        builder.ToTable("Jogos");
        builder.HasKey(j => j.Id);

        builder.Property(j => j.Nome).HasMaxLength(200).IsRequired();
        builder.Property(j => j.Preco).HasPrecision(10, 2).IsRequired();

        // Regra "nome único": o banco também garante, como última linha de defesa.
        builder.HasIndex(j => j.Nome).IsUnique();
    }
}
