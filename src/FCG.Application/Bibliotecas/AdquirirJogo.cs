using FCG.Application.Abstracoes;
using FCG.Application.Comum;

namespace FCG.Application.Bibliotecas;

/// <summary>
/// UsuarioId não é digitado pelo aluno: a API o lê de dentro do token (claim "sub").
/// Assim ninguém consegue colocar jogos na biblioteca de outra pessoa.
/// </summary>
public record AdquirirJogoEntrada(Guid UsuarioId, Guid JogoId);

/// <summary>
/// Caso de uso "Adquirir Jogo". Na Fase 1 é aquisição, sem preço nem pagamento
/// (a promoção aparece no Catálogo; vendas ficam para a próxima fase).
/// </summary>
public class AdquirirJogoCasoDeUso
{
    private readonly IJogoRepositorio _jogos;
    private readonly IBibliotecaRepositorio _bibliotecas;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IRelogio _relogio;

    public AdquirirJogoCasoDeUso(
        IJogoRepositorio jogos,
        IBibliotecaRepositorio bibliotecas,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IRelogio relogio)
    {
        _jogos = jogos;
        _bibliotecas = bibliotecas;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    public async Task ExecutarAsync(AdquirirJogoEntrada entrada)
    {
        // 1. O jogo existe na Loja?
        if (!await _jogos.ExisteAsync(entrada.JogoId))
            throw new RecursoNaoEncontradoException("Jogo não encontrado.");

        // Todo usuário ganha a biblioteca no cadastro; se faltar, é falha de dados, não do aluno.
        var biblioteca = await _bibliotecas.ObterPorUsuarioAsync(entrada.UsuarioId)
            ?? throw new RecursoNaoEncontradoException("Biblioteca não encontrada.");

        // 2. Já está na biblioteca? Quem decide é o domínio (Biblioteca.Adquirir).
        biblioteca.Adquirir(entrada.JogoId, _relogio.Agora);

        // 3. Grava o novo item; os jogos que já estavam continuam lá.
        await _unidadeDeTrabalho.SalvarAsync();
    }
}
