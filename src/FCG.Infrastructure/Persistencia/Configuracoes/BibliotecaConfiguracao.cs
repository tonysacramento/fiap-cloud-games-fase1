using FCG.Domain.Bibliotecas;
using FCG.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Persistencia.Configuracoes;

/// <summary>Tabelas Bibliotecas e ItensBiblioteca (contexto Conta).</summary>
internal class BibliotecaConfiguracao : IEntityTypeConfiguration<Biblioteca>
{
    public void Configure(EntityTypeBuilder<Biblioteca> builder)
    {
        builder.ToTable("Bibliotecas");
        builder.HasKey(b => b.Id);

        // Cada usuário tem uma única biblioteca. Usuário e Biblioteca são do mesmo contexto (Conta),
        // então aqui existe chave estrangeira.
        builder.HasIndex(b => b.UsuarioId).IsUnique();
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(b => b.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Os itens fazem parte do agregado Biblioteca: não existem sozinhos.
        builder.OwnsMany(b => b.Itens, itens =>
        {
            itens.ToTable("ItensBiblioteca");
            itens.WithOwner().HasForeignKey("BibliotecaId");

            // Regra "o mesmo jogo não pode ser adquirido duas vezes": a chave já impede repetição.
            itens.HasKey("BibliotecaId", nameof(ItemBiblioteca.JogoId));

            // Decisão do context map: a Biblioteca guarda só o Id do jogo.
            // Jogo é de outro contexto (Loja), por isso NÃO há chave estrangeira para Jogos.
            itens.Property(i => i.JogoId).IsRequired();
            itens.Property(i => i.DataAquisicao).IsRequired();
        });

        // Os itens são gravados pelo campo privado _itens (a lista pública é somente leitura).
        builder.Navigation(b => b.Itens).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
