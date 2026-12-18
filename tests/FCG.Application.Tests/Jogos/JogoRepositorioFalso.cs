using FCG.Application.Abstracoes;
using FCG.Domain.Jogos;

namespace FCG.Application.Tests.Jogos;

/// <summary>
/// Repositório de jogos "de mentira", em memória.
/// Compara nomes sem diferenciar maiúsculas de minúsculas, como o SQL Server faz por padrão.
/// </summary>
internal sealed class JogoRepositorioFalso : IJogoRepositorio
{
    public List<string> NomesExistentes { get; } = new();
    public List<Guid> IdsExistentes { get; } = new();
    public List<Jogo> Adicionados { get; } = new();
    public List<Jogo> Cadastrados { get; } = new();

    public Task<IReadOnlyList<Jogo>> ListarAsync() => Task.FromResult<IReadOnlyList<Jogo>>(Cadastrados);

    public Task<IReadOnlyList<Jogo>> ListarPorIdsAsync(IReadOnlyCollection<Guid> jogoIds) =>
        Task.FromResult<IReadOnlyList<Jogo>>(Cadastrados.Where(j => jogoIds.Contains(j.Id)).ToList());

    public Task<bool> NomeJaCadastradoAsync(string nome) =>
        Task.FromResult(NomesExistentes.Contains(nome, StringComparer.OrdinalIgnoreCase));

    public Task<bool> ExisteAsync(Guid jogoId) => Task.FromResult(IdsExistentes.Contains(jogoId));

    public void Adicionar(Jogo jogo) => Adicionados.Add(jogo);
}
