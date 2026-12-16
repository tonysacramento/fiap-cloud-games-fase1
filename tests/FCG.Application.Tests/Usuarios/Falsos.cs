using FCG.Application.Abstracoes;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Usuarios;

namespace FCG.Application.Tests.Usuarios;

// Implementações "de mentira", em memória, só para testar os casos de uso sem banco de dados.

internal sealed class UsuarioRepositorioFalso : IUsuarioRepositorio
{
    public List<string> EmailsExistentes { get; } = new();
    public List<Usuario> Adicionados { get; } = new();

    public Task<bool> EmailJaCadastradoAsync(string email) =>
        Task.FromResult(EmailsExistentes.Contains(email, StringComparer.OrdinalIgnoreCase));

    public void Adicionar(Usuario usuario) => Adicionados.Add(usuario);
}

internal sealed class BibliotecaRepositorioFalso : IBibliotecaRepositorio
{
    public List<Biblioteca> Adicionadas { get; } = new();

    public void Adicionar(Biblioteca biblioteca) => Adicionadas.Add(biblioteca);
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
