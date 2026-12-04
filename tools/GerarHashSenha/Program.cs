// Ferramenta local para gerar os hashes BCrypt da senha demo do seed.
//
// Uso (a senha NUNCA vai para arquivo, argumento ou saída — só para a variável):
//   SENHA_DEMO="<sua-senha-demo-local>" dotnet run --project tools/GerarHashSenha
//   ou: bash tools/gerar-hashes-senha-demo.sh
//
// Gera um hash por usuário do db/seed.sql (6 usuários, cada chamada usa um sal novo,
// por isso os 6 hashes são diferentes mesmo com a mesma senha) e imprime, para cada
// um, um UPDATE pronto para aplicar no banco. Depois cole os hashes no db/seed.sql
// (passo "Trocar a senha demo" do README) ou rode os UPDATEs no psql de um banco já
// carregado — e apague a saída do terminal. NÃO commite esta saída.
//
// O hash é gerado pelo mesmo método do login, IPasswordHasher.Gerar, implementado
// por BcryptPasswordHasher (BCrypt.Net.BCrypt.HashPassword(senha, 10) — work factor 10).
// Cada hash gerado é conferido com Verificar antes de ser impresso; se algum falhar,
// a ferramenta avisa e sai com erro em vez de entregar um hash inválido.

using FrioSolidario.Application.Common;
using FrioSolidario.Application.Security;
using FrioSolidario.Infrastructure.Security;

var senha = Environment.GetEnvironmentVariable("SENHA_DEMO");
if (string.IsNullOrWhiteSpace(senha))
{
    Console.Error.WriteLine("SENHA_DEMO não definida: exporte SENHA_DEMO no ambiente antes de rodar.");
    Console.Error.WriteLine("Exemplo: SENHA_DEMO=\"<sua-senha-demo-local>\" dotnet run --project tools/GerarHashSenha");
    return 2;
}

// Os 6 usuários do db/seed.sql, na mesma ordem (id, e-mail).
var usuarios = new (int Id, string Email)[]
{
    (1, "mariana.costa@caminhosdobem.example"),
    (2, "ana.rocha@caminhosdobem.example"),
    (3, "rafael.nunes@bairrosolidario.example"),
    (4, "bruna.oliveira@bairrosolidario.example"),
    (5, "carla.mendes@saborepartilha.example"),
    (6, "pedro.lima@saborepartilha.example"),
};

IPasswordHasher hasher = new BcryptPasswordHasher();

Console.WriteLine("-- Hashes BCrypt (work factor 10) da senha de SENHA_DEMO, via IPasswordHasher.Gerar.");
Console.WriteLine("-- Um hash por usuário do seed; cada chamada usa um sal novo.");
Console.WriteLine("-- NÃO commite esta saída: cole os hashes no db/seed.sql (ou rode os UPDATEs");
Console.WriteLine("-- abaixo no psql) e apague o terminal depois.");

var conferidos = 0;
foreach (var (id, email) in usuarios)
{
    string hash;
    try
    {
        hash = hasher.Gerar(senha);
    }
    catch (RegraDeNegocioException ex)
    {
        // Senha vazia ou com mais de 72 bytes em UTF-8: o hasher recusa antes de gerar.
        Console.Error.WriteLine($"Não foi possível gerar o hash do usuário {id}: {ex.Message}");
        return 3;
    }

    if (!hasher.Verificar(senha, hash))
    {
        Console.Error.WriteLine($"Hash gerado para o usuário {id} não confere com a senha — não use esta saída.");
        return 4;
    }

    conferidos++;
    Console.WriteLine($"UPDATE usuario SET senha_hash = '{hash}' WHERE id = {id}; -- {email}");
}

Console.WriteLine($"-- Verificação: {conferidos}/{usuarios.Length} hashes conferem com a senha de SENHA_DEMO.");
return 0;
