using FCG.Domain.Bibliotecas;
using FCG.Domain.Usuarios;

namespace FCG.Application.Abstracoes;

// "Soquetes" que a Application usa para falar com o banco.
// A Application só conhece estas interfaces; a Infra fornece as implementações com EF Core.

public interface IUsuarioRepositorio
{
    Task<bool> EmailJaCadastradoAsync(string email);
    void Adicionar(Usuario usuario);
}

public interface IBibliotecaRepositorio
{
    void Adicionar(Biblioteca biblioteca);
}

/// <summary>
/// Grava de uma vez tudo o que foi adicionado ou alterado.
/// Se algo falhar antes do SalvarAsync, nada vai para o banco.
/// </summary>
public interface IUnidadeDeTrabalho
{
    Task SalvarAsync();
}
