using FCG.Application.Abstracoes;
using FCG.Application.Comum;
using FCG.Domain.Comum;
using FCG.Domain.Promocoes;

namespace FCG.Application.Promocoes;

public record CriarPromocaoEntrada(Guid JogoId, int PercentualDesconto, DateOnly Inicio, DateOnly Fim);

/// <summary>
/// Caso de uso "Criar Promoção" (contexto Loja). Só o Administrador chega aqui (a API barra o Usuário).
/// </summary>
public class CriarPromocaoCasoDeUso
{
    private readonly IJogoRepositorio _jogos;
    private readonly IPromocaoRepositorio _promocoes;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IRelogio _relogio;

    public CriarPromocaoCasoDeUso(
        IJogoRepositorio jogos,
        IPromocaoRepositorio promocoes,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IRelogio relogio)
    {
        _jogos = jogos;
        _promocoes = promocoes;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    public async Task<Guid> ExecutarAsync(CriarPromocaoEntrada entrada)
    {
        // 1. Primeiro confira se a coisa existe, depois use: promoção para jogo fantasma não.
        if (!await _jogos.ExisteAsync(entrada.JogoId))
            throw new RecursoNaoEncontradoException("Jogo não encontrado.");

        // 2. A receita: o domínio confere desconto (1% a 99%) e datas (sem retroativa, fim >= início).
        var promocao = Promocao.Criar(
            entrada.JogoId, entrada.PercentualDesconto, entrada.Inicio, entrada.Fim, _relogio.Hoje);

        // 3. Regra "sem datas sobrepostas" no mesmo jogo: o banco traz as promoções, o domínio julga o conflito.
        var existentes = await _promocoes.ListarPorJogoAsync(entrada.JogoId);
        if (existentes.Any(existente => existente.ConflitaCom(promocao)))
            throw new RegraDeNegocioException("Já existe uma promoção válida para este jogo nesse período.");

        // 4. Grava a promoção.
        _promocoes.Adicionar(promocao);
        await _unidadeDeTrabalho.SalvarAsync();

        return promocao.Id;
    }
}
