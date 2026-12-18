using FCG.Application.Abstracoes;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Jogos;
using FCG.Domain.Promocoes;
using FCG.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Persistencia.Repositorios;

// "Lâmpadas" dos soquetes da Application, implementadas com EF Core.

internal class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly FcgDbContext _banco;
    public UsuarioRepositorio(FcgDbContext banco) => _banco = banco;

    public Task<bool> EmailJaCadastradoAsync(string email) =>
        _banco.Usuarios.AnyAsync(u => u.Email == email);

    public Task<Usuario?> ObterPorEmailAsync(string email) =>
        _banco.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public Task<Usuario?> ObterPorIdAsync(Guid usuarioId) =>
        _banco.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId);

    public async Task<IReadOnlyList<Usuario>> ListarInativosAsync() =>
        await _banco.Usuarios.AsNoTracking()
            .Where(u => u.Situacao == Situacao.Inativo)
            .OrderBy(u => u.DataInativacao)
            .ToListAsync();

    public void Adicionar(Usuario usuario) => _banco.Usuarios.Add(usuario);

    public void Remover(Usuario usuario) => _banco.Usuarios.Remove(usuario);
}

internal class BibliotecaRepositorio : IBibliotecaRepositorio
{
    private readonly FcgDbContext _banco;
    public BibliotecaRepositorio(FcgDbContext banco) => _banco = banco;

    // Os itens são "owned" (OwnsMany): o EF já os traz junto com a biblioteca.
    public Task<Biblioteca?> ObterPorUsuarioAsync(Guid usuarioId) =>
        _banco.Bibliotecas.FirstOrDefaultAsync(b => b.UsuarioId == usuarioId);

    public void Adicionar(Biblioteca biblioteca) => _banco.Bibliotecas.Add(biblioteca);

    public void Remover(Biblioteca biblioteca) => _banco.Bibliotecas.Remove(biblioteca);
}

internal class JogoRepositorio : IJogoRepositorio
{
    private readonly FcgDbContext _banco;
    public JogoRepositorio(FcgDbContext banco) => _banco = banco;

    // A regra "zelda = Zelda" é explícita aqui (ToUpper), e não escondida na configuração do banco:
    // assim ela vale em qualquer banco. O índice único do nome é a segunda camada de proteção.
    public Task<bool> NomeJaCadastradoAsync(string nome) =>
        _banco.Jogos.AnyAsync(j => j.Nome.ToUpper() == nome.ToUpper());

    public Task<bool> ExisteAsync(Guid jogoId) => _banco.Jogos.AnyAsync(j => j.Id == jogoId);

    // Leitura pura (Catálogo): AsNoTracking dispensa o EF de "ficar de olho" nesses objetos.
    public async Task<IReadOnlyList<Jogo>> ListarAsync() =>
        await _banco.Jogos.AsNoTracking().OrderBy(j => j.Nome).ToListAsync();

    public async Task<IReadOnlyList<Jogo>> ListarPorIdsAsync(IReadOnlyCollection<Guid> jogoIds) =>
        await _banco.Jogos.AsNoTracking().Where(j => jogoIds.Contains(j.Id)).ToListAsync();

    public void Adicionar(Jogo jogo) => _banco.Jogos.Add(jogo);
}

internal class PromocaoRepositorio : IPromocaoRepositorio
{
    private readonly FcgDbContext _banco;
    public PromocaoRepositorio(FcgDbContext banco) => _banco = banco;

    public async Task<IReadOnlyList<Promocao>> ListarPorJogoAsync(Guid jogoId) =>
        await _banco.Promocoes.Where(p => p.JogoId == jogoId).ToListAsync();

    public async Task<IReadOnlyList<Promocao>> ListarAsync() =>
        await _banco.Promocoes.AsNoTracking().ToListAsync();

    public void Adicionar(Promocao promocao) => _banco.Promocoes.Add(promocao);
}

internal class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly FcgDbContext _banco;
    public UnidadeDeTrabalho(FcgDbContext banco) => _banco = banco;

    public Task SalvarAsync() => _banco.SaveChangesAsync();
}
