using Biltiful.ConsoleApp.Repositories;
using Biltiful.ConsoleApp.Services;
using Xunit;
namespace Biltiful.Tests;

public class AutenticacaoServiceTests : IDisposable
{
    private readonly string _a = Path.GetTempFileName();
    public AutenticacaoServiceTests() => File.WriteAllLines(_a,
        ["1;Vendas;vendas;vend123;VENDAS;A",
        "2;Inativo;inativo;teste123;VENDAS;I"]);
    private AutenticacaoService S() => new(new UsuarioRepositorio(_a));
    [Fact]
    public void AutenticaAtivo() =>
        Assert.NotNull(S().Autenticar("vendas", "vend123"));
    [Fact]
    public void NegaSenhaErrada() =>
        Assert.Null(S().Autenticar("vendas", "erro"));
    [Fact]
    public void NegaInativo() =>
        Assert.Null(S().Autenticar("inativo", "teste123"));
    public void Dispose() => File.Delete(_a);
}
