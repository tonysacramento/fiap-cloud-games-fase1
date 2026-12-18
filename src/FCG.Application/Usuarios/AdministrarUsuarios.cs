using FCG.Application.Abstracoes;
using FCG.Application.Comum;
using FCG.Domain.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Application.Usuarios;

/// <summary>
/// Operações do Administrador sobre os usuários. Só o Administrador chega aqui (a API barra o Usuário).
/// As regras de prazo (6 meses) moram no domínio; aqui fica só a ordem dos passos.
/// </summary>
public class AdministrarUsuariosCasoDeUso
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IBibliotecaRepositorio _bibliotecas;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IRelogio _relogio;

    public AdministrarUsuariosCasoDeUso(
        IUsuarioRepositorio usuarios,
        IBibliotecaRepositorio bibliotecas,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IRelogio relogio)
    {
        _usuarios = usuarios;
        _bibliotecas = bibliotecas;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    public async Task PromoverAsync(Guid usuarioId)
    {
        var usuario = await ObterOuRecusarAsync(usuarioId);
        usuario.Promover();
        await _unidadeDeTrabalho.SalvarAsync();
    }

    /// <param name="adminId">Quem está pedindo (vem do token).</param>
    public async Task InativarAsync(Guid adminId, Guid usuarioId)
    {
        var usuario = await ObterOuRecusarAsync(usuarioId);

        // Regra do grupo: o admin não se inativa. Isso sozinho garante que sempre sobra um admin ativo.
        if (usuario.Id == adminId)
            throw new RegraDeNegocioException("Você não pode inativar a sua própria conta.");

        usuario.Inativar(_relogio.Agora);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    public async Task ReativarAsync(Guid usuarioId)
    {
        var usuario = await ObterOuRecusarAsync(usuarioId);
        usuario.Reativar(_relogio.Agora); // o domínio recusa depois de 6 meses
        await _unidadeDeTrabalho.SalvarAsync();
    }

    public async Task ExcluirAsync(Guid usuarioId)
    {
        var usuario = await ObterOuRecusarAsync(usuarioId);
        usuario.ValidarExclusao(_relogio.Agora); // o domínio recusa antes de 6 meses

        // LGPD: excluído é excluído. A retenção já aconteceu durante os 6 meses de inatividade.
        var biblioteca = await _bibliotecas.ObterPorUsuarioAsync(usuario.Id);
        if (biblioteca is not null)
            _bibliotecas.Remover(biblioteca);
        _usuarios.Remover(usuario);

        await _unidadeDeTrabalho.SalvarAsync();
    }

    // Primeiro confira se a coisa existe, depois use.
    private async Task<Usuario> ObterOuRecusarAsync(Guid usuarioId) =>
        await _usuarios.ObterPorIdAsync(usuarioId)
        ?? throw new RecursoNaoEncontradoException("Usuário não encontrado.");
}
