using Biltiful.ConsoleApp.Constants;
using Biltiful.ConsoleApp.Models;
using Biltiful.ConsoleApp.Services;
using Xunit;
namespace Biltiful.Tests;

public class AutorizacaoServiceTests
{
    private readonly AutorizacaoService _s = new();
    private static Usuario U(string p) => new()
    {
        Perfil = p,
        Situacao = 'A'
    };
    [Theory]
    [InlineData(Modulos.Administracao)]
    [InlineData(Modulos.Producao)]
    [InlineData(Modulos.Vendas)]
    [InlineData(Modulos.Compras)]
    public void AdminAcessaTudo(string m) =>
        Assert.True(_s.PodeAcessar(U(Perfis.Admin), m));
    [Fact]
    public void ProducaoAcessaProducao() =>
        Assert.True(_s.PodeAcessar(U(Perfis.Producao), Modulos.Producao));
    [Fact]
    public void VendasAcessaVendas() =>
        Assert.True(_s.PodeAcessar(U(Perfis.Vendas), Modulos.Vendas));
    [Fact]
    public void ComprasAcessaCompras() =>
        Assert.True(_s.PodeAcessar(U(Perfis.Compras), Modulos.Compras));
}
