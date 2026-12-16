using FCG.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Persistencia.Configuracoes;

/// <summary>Tabela Usuarios (contexto Conta).</summary>
internal class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(254).IsRequired();
        builder.Property(u => u.SenhaHash).HasMaxLength(500).IsRequired();
        builder.Property(u => u.Perfil).IsRequired();
        builder.Property(u => u.Situacao).IsRequired();
        builder.Property(u => u.DataInativacao);

        // Regra "e-mail único": o banco também garante, como última linha de defesa.
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
