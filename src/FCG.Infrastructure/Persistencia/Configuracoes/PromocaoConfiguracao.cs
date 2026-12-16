using FCG.Domain.Jogos;
using FCG.Domain.Promocoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Persistencia.Configuracoes;

/// <summary>Tabela Promocoes (contexto Loja).</summary>
internal class PromocaoConfiguracao : IEntityTypeConfiguration<Promocao>
{
    public void Configure(EntityTypeBuilder<Promocao> builder)
    {
        builder.ToTable("Promocoes");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PercentualDesconto).IsRequired();
        builder.Property(p => p.Inicio).IsRequired();
        builder.Property(p => p.Fim).IsRequired();

        // Promoção e Jogo são do mesmo contexto (Loja), então aqui existe chave estrangeira.
        // O índice ajuda a procurar promoções do mesmo jogo (regra "sem datas sobrepostas").
        builder.HasOne<Jogo>()
            .WithMany()
            .HasForeignKey(p => p.JogoId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => p.JogoId);
    }
}
