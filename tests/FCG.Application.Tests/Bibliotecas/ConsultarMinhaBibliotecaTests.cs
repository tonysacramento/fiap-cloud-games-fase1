using FCG.Application.Bibliotecas;
using FCG.Application.Tests.Jogos;
using FCG.Application.Tests.Usuarios;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Jogos;

namespace FCG.Application.Tests.Bibliotecas;

/// <summary>
/// Testes do read model "Minha Biblioteca", escritos ANTES da implementação (TDD).
/// Decisões do grupo:
///  - só com login: o Id do usuário vem do token ("sub")
///  - cada item mostra jogoId, nome e adquiridoEm
///  - a Biblioteca guarda só o Id do jogo; na LEITURA o nome é buscado na Loja (ler não quebra a separação dos contextos)
/// </summary>
public class ConsultarMinhaBibliotecaTests
{
    private readonly Guid _tony = Guid.NewGuid();
    private readonly Guid _maria = Guid.NewGuid();

    private readonly JogoRepositorioFalso _jogos = new();
    private readonly BibliotecaRepositorioFalso _bibliotecas = new();

    private ConsultarMinhaBibliotecaCasoDeUso CriarCasoDeUso() => new(_bibliotecas, _jogos);

    private Jogo NaLoja(string nome)
    {
        var jogo = Jogo.Cadastrar(nome, 99.90m);
        _jogos.Cadastrados.Add(jogo);
        return jogo;
    }

    private Biblioteca BibliotecaDe(Guid usuarioId)
    {
        var biblioteca = Biblioteca.Criar(usuarioId);
        _bibliotecas.Existentes.Add(biblioteca);
        return biblioteca;
    }

    // 1
    [Fact]
    public async Task Biblioteca_com_jogos_deve_mostrar_id_nome_e_data_de_aquisicao()
    {
        var zelda = NaLoja("Zelda");
        var mario = NaLoja("Mario");
        var doTony = BibliotecaDe(_tony);
        doTony.Adquirir(zelda.Id, new DateTime(2026, 12, 18, 10, 0, 0));
        doTony.Adquirir(mario.Id, new DateTime(2026, 12, 20, 15, 30, 0));

        var itens = await CriarCasoDeUso().ExecutarAsync(_tony);

        Assert.Collection(itens,
            item => { Assert.Equal(zelda.Id, item.JogoId); Assert.Equal("Zelda", item.Nome); Assert.Equal(new DateOnly(2026, 12, 18), item.AdquiridoEm); },
            item => { Assert.Equal(mario.Id, item.JogoId); Assert.Equal("Mario", item.Nome); Assert.Equal(new DateOnly(2026, 12, 20), item.AdquiridoEm); });
    }

    // 2
    [Fact]
    public async Task Biblioteca_vazia_deve_devolver_lista_vazia()
    {
        NaLoja("Zelda");
        BibliotecaDe(_tony);

        Assert.Empty(await CriarCasoDeUso().ExecutarAsync(_tony));
    }

    // 3
    [Fact]
    public async Task Cada_usuario_ve_somente_a_propria_biblioteca()
    {
        var fifa = NaLoja("FIFA");
        BibliotecaDe(_maria).Adquirir(fifa.Id, new DateTime(2026, 12, 18));
        BibliotecaDe(_tony);

        Assert.Empty(await CriarCasoDeUso().ExecutarAsync(_tony));
    }
}
