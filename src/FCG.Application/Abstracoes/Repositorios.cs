using FCG.Domain.Bibliotecas;
using FCG.Domain.Jogos;
using FCG.Domain.Promocoes;
using FCG.Domain.Usuarios;

namespace FCG.Application.Abstracoes;

// "Soquetes" que a Application usa para falar com o banco.
// A Application só conhece estas interfaces; a Infra fornece as implementações com EF Core.

public interface IUsuarioRepositorio
{
    Task<bool> EmailJaCadastradoAsync(string email);
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(Guid usuarioId);
    Task<IReadOnlyList<Usuario>> ListarInativosAsync();
    void Adicionar(Usuario usuario);
    void Remover(Usuario usuario);
}

public interface IBibliotecaRepositorio
{
    Task<Biblioteca?> ObterPorUsuarioAsync(Guid usuarioId);
    void Adicionar(Biblioteca biblioteca);
    void Remover(Biblioteca biblioteca);
}

public interface IJogoRepositorio
{
    /// <summary>Não diferencia maiúsculas de minúsculas: "zelda" e "Zelda" são o mesmo jogo.</summary>
    Task<bool> NomeJaCadastradoAsync(string nome);
    Task<bool> ExisteAsync(Guid jogoId);
    Task<IReadOnlyList<Jogo>> ListarAsync();
    Task<IReadOnlyList<Jogo>> ListarPorIdsAsync(IReadOnlyCollection<Guid> jogoIds);
    void Adicionar(Jogo jogo);
}

public interface IPromocaoRepositorio
{
    /// <summary>Devolve as promoções do jogo; quem decide se há conflito é o domínio (Promocao.ConflitaCom).</summary>
    Task<IReadOnlyList<Promocao>> ListarPorJogoAsync(Guid jogoId);
    Task<IReadOnlyList<Promocao>> ListarAsync();
    void Adicionar(Promocao promocao);
}

/// <summary>
/// Grava de uma vez tudo o que foi adicionado ou alterado.
/// Se algo falhar antes do SalvarAsync, nada vai para o banco.
/// </summary>
public interface IUnidadeDeTrabalho
{
    Task SalvarAsync();
}

/// <summary>
/// Gera o token de acesso de um usuário autenticado.
/// A Application só pede "um token"; a Infra sabe montar o JWT (biblioteca, chave e expiração).
/// </summary>
public interface IGeradorDeToken
{
    string Gerar(Usuario usuario);
}
