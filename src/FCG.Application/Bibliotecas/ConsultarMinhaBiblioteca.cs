using FCG.Application.Abstracoes;

namespace FCG.Application.Bibliotecas;

public record JogoDaBiblioteca(Guid JogoId, string Nome, DateOnly AdquiridoEm);

/// <summary>
/// Read model "Minha Biblioteca" (só com login; o Id do usuário vem do token).
/// A Biblioteca (contexto Conta) guarda só o Id do jogo; na leitura, o nome é buscado na Loja.
/// Ler não altera nada, então juntar os dois contextos aqui não quebra a separação.
/// </summary>
public class ConsultarMinhaBibliotecaCasoDeUso
{
    private readonly IBibliotecaRepositorio _bibliotecas;
    private readonly IJogoRepositorio _jogos;

    public ConsultarMinhaBibliotecaCasoDeUso(IBibliotecaRepositorio bibliotecas, IJogoRepositorio jogos)
    {
        _bibliotecas = bibliotecas;
        _jogos = jogos;
    }

    public async Task<IReadOnlyList<JogoDaBiblioteca>> ExecutarAsync(Guid usuarioId)
    {
        var biblioteca = await _bibliotecas.ObterPorUsuarioAsync(usuarioId);
        if (biblioteca is null || biblioteca.Itens.Count == 0)
            return Array.Empty<JogoDaBiblioteca>();

        // Uma única ida ao banco para buscar todos os nomes de uma vez.
        var ids = biblioteca.Itens.Select(item => item.JogoId).ToList();
        var nomes = (await _jogos.ListarPorIdsAsync(ids)).ToDictionary(jogo => jogo.Id, jogo => jogo.Nome);

        return biblioteca.Itens
            .OrderBy(item => item.DataAquisicao)
            .Select(item => new JogoDaBiblioteca(
                item.JogoId,
                nomes.GetValueOrDefault(item.JogoId, "(jogo indisponível)"),
                DateOnly.FromDateTime(item.DataAquisicao)))
            .ToList();
    }
}
