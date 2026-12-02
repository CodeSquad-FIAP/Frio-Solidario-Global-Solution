namespace FrioSolidario.Infrastructure.Security;

/// <summary>
/// Configuracao do token (<c>Jwt</c> no appsettings). A chave nao e versionada: vem de
/// <c>Jwt__Key</c> e, em Development sem chave, a API gera uma efemera em memoria.
/// </summary>
public sealed class JwtOptions
{
    public const string Secao = "Jwt";

    public string Issuer { get; set; } = "FrioSolidario";

    public string Audience { get; set; } = "FrioSolidarioApp";

    /// <summary>Chave simetrica (HMAC-SHA256); precisa de pelo menos 32 caracteres.</summary>
    public string Key { get; set; } = string.Empty;

    public int ExpiraMinutos { get; set; } = 480;
}
