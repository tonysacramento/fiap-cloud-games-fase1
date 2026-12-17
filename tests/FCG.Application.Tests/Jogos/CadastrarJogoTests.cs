using FCG.Application.Jogos;
using FCG.Application.Tests.Usuarios;
using FCG.Domain.Comum;

namespace FCG.Application.Tests.Jogos;

/// <summary>
/// Testes do caso de uso "Cadastrar Jogo" (contexto Loja), escritos ANTES da implementação (TDD).
/// Roteiro definido pelo grupo:
///  - nome já existe (sem diferenciar maiúsculas e espaços nas pontas) → "Este jogo já está cadastrado na loja."
///  - o domínio valida o jogo (nome não vazio, preço não negativo)
///  - salva o jogo na Loja
/// Só o Administrador chega aqui: quem barra o Usuário é a API ([Authorize]).
/// </summary>
public class CadastrarJogoTests
{
    private readonly JogoRepositorioFalso _jogos = new();
    private readonly UnidadeDeTrabalhoFalsa _unidadeDeTrabalho = new();

    private CadastrarJogoCasoDeUso CriarCasoDeUso() => new(_jogos, _unidadeDeTrabalho);

    [Fact]
    public async Task Cadastrar_jogo_com_nome_novo_deve_salvar_o_jogo()
    {
        var jogoId = await CriarCasoDeUso().ExecutarAsync(new CadastrarJogoEntrada("Zelda", 199.90m));

        var jogo = Assert.Single(_jogos.Adicionados);
        Assert.Equal(jogoId, jogo.Id);
        Assert.Equal("Zelda", jogo.Nome);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    [Theory]
    [InlineData("Zelda")]    // mesmo nome
    [InlineData("zelda")]    // maiúsculas diferentes: mesmo jogo
    [InlineData(" Zelda ")]  // espaços nas pontas: mesmo jogo
    public async Task Cadastrar_jogo_com_nome_ja_existente_deve_ser_recusado_e_nada_e_salvo(string nome)
    {
        _jogos.NomesExistentes.Add("Zelda");

        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => CriarCasoDeUso().ExecutarAsync(new CadastrarJogoEntrada(nome, 199.90m)));

        Assert.Equal("Este jogo já está cadastrado na loja.", erro.Message);
        Assert.Empty(_jogos.Adicionados);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    [Fact]
    public async Task Cadastrar_jogo_com_preco_negativo_deve_ser_recusado_e_nada_e_salvo()
    {
        await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => CriarCasoDeUso().ExecutarAsync(new CadastrarJogoEntrada("Zelda", -1m)));

        Assert.Empty(_jogos.Adicionados);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }
}
