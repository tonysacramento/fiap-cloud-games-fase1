using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Tests;

/// <summary>
/// Testes de integração do porteiro ([Authorize]) e do middleware de erros, com requisições HTTP de verdade.
/// Conferem a tabela de acesso decidida pelo grupo e os códigos 400, 401, 403 e 404.
/// </summary>
public class PorteiroEErrosTests : IDisposable
{
    private readonly FabricaDaApi _fabrica = new();
    private readonly HttpClient _cliente;

    public PorteiroEErrosTests() => _cliente = _fabrica.CreateClient();

    public void Dispose() => _fabrica.Dispose();

    private static object NovoJogo(string nome = "Zelda") => new { nome, preco = 199.90m };

    [Fact]
    public async Task Catalogo_e_publico()
    {
        var resposta = await _cliente.GetAsync("/api/jogos");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task Cadastrar_jogo_sem_token_deve_responder_401()
    {
        var resposta = await _cliente.PostAsJsonAsync("/api/jogos", NovoJogo());

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Cadastrar_jogo_como_usuario_deve_responder_403()
    {
        FabricaDaApi.UsarToken(_cliente, await _fabrica.CadastrarELogarAsync(_cliente, "tony@fiap.com.br"));

        var resposta = await _cliente.PostAsJsonAsync("/api/jogos", NovoJogo());

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task Cadastrar_jogo_como_administrador_deve_responder_201_e_aparecer_no_catalogo()
    {
        FabricaDaApi.UsarToken(_cliente, await _fabrica.CadastrarELogarAsync(_cliente, "ana@fcg.com.br", administrador: true));

        var resposta = await _cliente.PostAsJsonAsync("/api/jogos", NovoJogo());
        var catalogo = await _cliente.GetFromJsonAsync<List<ItemDoCatalogo>>("/api/jogos");

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var zelda = Assert.Single(catalogo!);
        Assert.Equal("Zelda", zelda.Nome);
        Assert.Null(zelda.Desconto);
    }

    [Fact]
    public async Task Regra_de_negocio_quebrada_deve_responder_400_com_a_mensagem_amigavel()
    {
        FabricaDaApi.UsarToken(_cliente, await _fabrica.CadastrarELogarAsync(_cliente, "ana@fcg.com.br", administrador: true));
        await _cliente.PostAsJsonAsync("/api/jogos", NovoJogo());

        var resposta = await _cliente.PostAsJsonAsync("/api/jogos", NovoJogo(" zelda "));
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("Este jogo já está cadastrado na loja.", problema!.Detail);
    }

    [Fact]
    public async Task Promocao_para_jogo_inexistente_deve_responder_404()
    {
        FabricaDaApi.UsarToken(_cliente, await _fabrica.CadastrarELogarAsync(_cliente, "ana@fcg.com.br", administrador: true));
        var hoje = DateOnly.FromDateTime(DateTime.Now);

        var resposta = await _cliente.PostAsJsonAsync("/api/promocoes",
            new { jogoId = Guid.NewGuid(), percentualDesconto = 20, inicio = hoje, fim = hoje.AddDays(7) });
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("Jogo não encontrado.", problema!.Detail);
    }

    [Fact]
    public async Task Login_com_senha_errada_deve_responder_401_com_a_mensagem_generica()
    {
        await _fabrica.CadastrarELogarAsync(_cliente, "tony@fiap.com.br");

        var resposta = await _cliente.PostAsJsonAsync("/api/usuarios/login", new { email = "tony@fiap.com.br", senha = "Errada@123" });
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal("E-mail ou senha inválidos.", problema!.Detail);
    }

    [Fact]
    public async Task Usuario_adquire_jogo_e_ve_na_propria_biblioteca()
    {
        var cliente = _fabrica.CreateClient();
        FabricaDaApi.UsarToken(cliente, await _fabrica.CadastrarELogarAsync(cliente, "ana@fcg.com.br", administrador: true));
        await cliente.PostAsJsonAsync("/api/jogos", NovoJogo());
        var jogoId = (await cliente.GetFromJsonAsync<List<ItemDoCatalogo>>("/api/jogos"))!.Single().Id;

        FabricaDaApi.UsarToken(_cliente, await _fabrica.CadastrarELogarAsync(_cliente, "tony@fiap.com.br"));
        var aquisicao = await _cliente.PostAsJsonAsync("/api/minha-biblioteca/jogos", new { jogoId });
        var biblioteca = await _cliente.GetFromJsonAsync<List<JogoNaBiblioteca>>("/api/minha-biblioteca");

        Assert.Equal(HttpStatusCode.NoContent, aquisicao.StatusCode);
        Assert.Equal("Zelda", Assert.Single(biblioteca!).Nome);
    }

    [Fact]
    public async Task Minha_biblioteca_sem_token_deve_responder_401()
    {
        var resposta = await _cliente.GetAsync("/api/minha-biblioteca");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Gestao_de_usuarios_como_usuario_deve_responder_403()
    {
        FabricaDaApi.UsarToken(_cliente, await _fabrica.CadastrarELogarAsync(_cliente, "tony@fiap.com.br"));

        var resposta = await _cliente.GetAsync("/api/admin/usuarios/inativos");

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task Swagger_deve_estar_disponivel_em_desenvolvimento()
    {
        var resposta = await _cliente.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    private record ItemDoCatalogo(Guid Id, string Nome, decimal Preco, int? Desconto, decimal PrecoFinal);
    private record JogoNaBiblioteca(Guid JogoId, string Nome);
}
