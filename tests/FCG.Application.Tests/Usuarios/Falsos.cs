using FCG.Application.Abstracoes;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Usuarios;

namespace FCG.Application.Tests.Usuarios;

// Implementações "de mentira", em memória, só para testar os casos de uso sem banco de dados.

internal sealed class UsuarioRepositorioFalso : IUsuarioRepositorio
{
    public List<string> EmailsExistentes { get; } = new();
    public List<Usuario> Existentes { get; } = new();
    public List<Usuario> Adicionados { get; } = new();

    public Task<bool> EmailJaCadastradoAsync(string email) =>
        Task.FromResult(EmailsExistentes.Contains(email, StringComparer.OrdinalIgnoreCase));

    public Task<Usuario?> ObterPorEmailAsync(string email) =>
        Task.FromResult(Existentes.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

    public void Adicionar(Usuario usuario) => Adicionados.Add(usuario);

    public List<Usuario> Removidos { get; } = new();

    public Task<Usuario?> ObterPorIdAsync(Guid usuarioId) =>
        Task.FromResult(Existentes.FirstOrDefault(u => u.Id == usuarioId));

    public Task<IReadOnlyList<Usuario>> ListarInativosAsync() =>
        Task.FromResult<IReadOnlyList<Usuario>>(Existentes.Where(u => u.Situacao == Situacao.Inativo).ToList());

    public void Remover(Usuario usuario) => Removidos.Add(usuario);
}

internal sealed class BibliotecaRepositorioFalso : IBibliotecaRepositorio
{
    public List<Biblioteca> Existentes { get; } = new();
    public List<Biblioteca> Adicionadas { get; } = new();

    public Task<Biblioteca?> ObterPorUsuarioAsync(Guid usuarioId) =>
        Task.FromResult(Existentes.FirstOrDefault(b => b.UsuarioId == usuarioId));

    public void Adicionar(Biblioteca biblioteca) => Adicionadas.Add(biblioteca);

    public List<Biblioteca> Removidas { get; } = new();

    public void Remover(Biblioteca biblioteca) => Removidas.Add(biblioteca);
}

internal sealed class UnidadeDeTrabalhoFalsa : IUnidadeDeTrabalho
{
    public int VezesSalvo { get; private set; }

    public Task SalvarAsync()
    {
        VezesSalvo++;
        return Task.CompletedTask;
    }
}

internal sealed class HasherDeSenhaFalso : IHasherDeSenha
{
    public string GerarHash(string senha) => $"hash::{senha}";
    public bool Conferir(string senha, string hash) => hash == GerarHash(senha);
}

internal sealed class GeradorDeTokenFalso : IGeradorDeToken
{
    public string Gerar(Usuario usuario) => $"token-de::{usuario.Id}";
}
