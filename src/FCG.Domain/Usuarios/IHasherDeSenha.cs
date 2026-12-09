namespace FCG.Domain.Usuarios;

/// <summary>
/// Gera e confere o hash de uma senha.
/// O domínio só declara o que precisa; a implementação (PBKDF2) fica na Infra.
/// </summary>
public interface IHasherDeSenha
{
    string GerarHash(string senha);
    bool Conferir(string senha, string hash);
}
