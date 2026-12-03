using Conde.Autodescritivos;

namespace Conde.Autodescritivos.Testes;

public class DescricaoTestes
{
    [Fact]
    public void O_da_base_10_se_descreve()
    {
        var x = new[] { 6, 2, 1, 0, 0, 0, 1, 0, 0, 0 };
        Assert.Equal(x, Descricao.Descreve(x));
    }

    [Fact]
    public void Descrever_conta_cada_valor()
    {
        Assert.Equal(new[] { 2, 1, 1, 0 }, Descricao.Descreve(new[] { 0, 2, 1, 0 }));
        // valor igual a base nao tem casa para ser contado
        Assert.Equal(new[] { 1, 0 }, Descricao.Descreve(new[] { 0, 2 }));
    }

    [Fact]
    public void As_particoes_de_6_sao_11()
    {
        var p = Descricao.Particoes(6).ToList();
        Assert.Equal(11, p.Count);
        Assert.All(p, v => Assert.Equal(6, v.Sum()));
    }

    [Fact]
    public void As_particoes_de_30_sao_5604()
    {
        Assert.Equal(5604, Descricao.Particoes(30).Count());
    }

    [Theory]
    [InlineData(7)]
    [InlineData(10)]
    [InlineData(20)]
    public void A_formula_se_descreve(int b)
    {
        var f = Descricao.Formula(b);
        Assert.Equal(f, Descricao.Descreve(f));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(10)]
    [InlineData(25)]
    public void O_par_da_formula_um_descreve_o_outro(int b)
    {
        var (x, y) = Descricao.ParDaFormula(b);
        Assert.Equal(y, Descricao.Descreve(x));
        Assert.Equal(x, Descricao.Descreve(y));
    }

    [Fact]
    public void Escrita_e_valor()
    {
        Assert.Equal("1210", Descricao.Escreve(new[] { 1, 2, 1, 0 }));
        Assert.Equal(100, (int)Descricao.Valor(new[] { 1, 2, 1, 0 }, 4));
        Assert.Equal("W2", Descricao.Escreve(new[] { 32, 2 }));
    }
}
