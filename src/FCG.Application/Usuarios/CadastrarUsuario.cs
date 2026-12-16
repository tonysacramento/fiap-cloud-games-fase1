using FCG.Application.Abstracoes;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Application.Usuarios;

public record CadastrarUsuarioEntrada(string Nome, string Email, string Senha);

/// <summary>
/// Caso de uso "Cadastrar Usuário" (o "chefe de cozinha"): não tem regras próprias,
/// só a ordem dos passos definida pelo grupo.
/// </summary>
public class CadastrarUsuarioCasoDeUso
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IBibliotecaRepositorio _bibliotecas;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IHasherDeSenha _hasher;

    public CadastrarUsuarioCasoDeUso(
        IUsuarioRepositorio usuarios,
        IBibliotecaRepositorio bibliotecas,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IHasherDeSenha hasher)
    {
        _usuarios = usuarios;
        _bibliotecas = bibliotecas;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _hasher = hasher;
    }

    public async Task<Guid> ExecutarAsync(CadastrarUsuarioEntrada entrada)
    {
        // 1. Regra "e-mail único": depende do banco, por isso fica aqui e não no domínio.
        if (await _usuarios.EmailJaCadastradoAsync(entrada.Email))
            throw new RegraDeNegocioException("Este e-mail já está cadastrado.");

        // 2. A receita: o domínio confere senha forte e formato do e-mail.
        var usuario = Usuario.Cadastrar(entrada.Nome, entrada.Email, entrada.Senha, _hasher);

        // 3. Todo aluno nasce com a biblioteca vazia, pronto para adquirir jogos.
        var biblioteca = Biblioteca.Criar(usuario.Id);

        // 4. Salva tudo de uma vez. Se qualquer passo acima falhar, nada chega aqui.
        _usuarios.Adicionar(usuario);
        _bibliotecas.Adicionar(biblioteca);
        await _unidadeDeTrabalho.SalvarAsync();

        return usuario.Id;
    }
}
