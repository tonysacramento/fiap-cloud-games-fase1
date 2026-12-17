using FCG.Application.Abstracoes;
using FCG.Domain.Comum;
using FCG.Domain.Jogos;

namespace FCG.Application.Jogos;

public record CadastrarJogoEntrada(string Nome, decimal Preco);

/// <summary>
/// Caso de uso "Cadastrar Jogo" (contexto Loja). Só o Administrador chega aqui:
/// quem barra o Usuário é a API, com [Authorize(Roles = "Administrador")].
/// </summary>
public class CadastrarJogoCasoDeUso
{
    private readonly IJogoRepositorio _jogos;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public CadastrarJogoCasoDeUso(IJogoRepositorio jogos, IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _jogos = jogos;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<Guid> ExecutarAsync(CadastrarJogoEntrada entrada)
    {
        // 1. A receita: o domínio recusa nome vazio e preço negativo, e limpa os espaços das pontas.
        var jogo = Jogo.Cadastrar(entrada.Nome, entrada.Preco);

        // 2. Regra "nome único": depende do banco. Usa o nome já limpo (" Zelda " vira "Zelda").
        if (await _jogos.NomeJaCadastradoAsync(jogo.Nome))
            throw new RegraDeNegocioException("Este jogo já está cadastrado na loja.");

        // 3. Grava o jogo na Loja.
        _jogos.Adicionar(jogo);
        await _unidadeDeTrabalho.SalvarAsync();

        return jogo.Id;
    }
}
