using FCG.Application.Abstracoes;

namespace FCG.Application.Usuarios;

public record UsuarioInativo(Guid Id, string Nome, string Email, DateOnly InativadoEm, DateOnly PodeExcluirAPartirDe);

/// <summary>
/// Read model "Usuários Inativos": de onde o Administrador escolhe quem excluir (decisão do Event Storming).
/// Ordenado pelos inativos há mais tempo, que são os primeiros a poder ser excluídos.
/// </summary>
public class ListarUsuariosInativosCasoDeUso
{
    private readonly IUsuarioRepositorio _usuarios;

    public ListarUsuariosInativosCasoDeUso(IUsuarioRepositorio usuarios) => _usuarios = usuarios;

    public async Task<IReadOnlyList<UsuarioInativo>> ExecutarAsync() =>
        (await _usuarios.ListarInativosAsync())
            .OrderBy(usuario => usuario.DataInativacao)
            .Select(usuario => new UsuarioInativo(
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                DateOnly.FromDateTime(usuario.DataInativacao!.Value),
                DateOnly.FromDateTime(usuario.PodeSerExcluidoAPartirDe!.Value)))
            .ToList();
}
