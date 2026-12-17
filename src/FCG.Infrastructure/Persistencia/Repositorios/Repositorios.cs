using FCG.Application.Abstracoes;
using FCG.Domain.Bibliotecas;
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

    public void Adicionar(Usuario usuario) => _banco.Usuarios.Add(usuario);
}

internal class BibliotecaRepositorio : IBibliotecaRepositorio
{
    private readonly FcgDbContext _banco;
    public BibliotecaRepositorio(FcgDbContext banco) => _banco = banco;

    public void Adicionar(Biblioteca biblioteca) => _banco.Bibliotecas.Add(biblioteca);
}

internal class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly FcgDbContext _banco;
    public UnidadeDeTrabalho(FcgDbContext banco) => _banco = banco;

    public Task SalvarAsync() => _banco.SaveChangesAsync();
}
