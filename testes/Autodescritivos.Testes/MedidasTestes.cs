using Conde.Autodescritivos;

namespace Conde.Autodescritivos.Testes;

/// <summary>Os numeros do README presos.</summary>
public class MedidasTestes
{
    [Fact]
    public void As_bases_pequenas()
    {
        var l = Medidas.FixosAte(7);
        Assert.Equal(new[] { 0, 0, 2, 1, 0, 1 }, l.Select(x => x.Fixos.Count));
        Assert.Equal(new[] { "1210", "2020" }, l.Single(x => x.Base == 4).Fixos.Select(Descricao.Escreve));
        Assert.Equal("21200", Descricao.Escreve(l.Single(x => x.Base == 5).Fixos.Single()));
        Assert.Equal("3211000", Descricao.Escreve(l.Single(x => x.Base == 7).Fixos.Single()));
    }

    [Fact]
    public void De_7_a_36_um_so_e_o_da_formula()
    {
        Assert.All(Medidas.FixosAte(36).Where(x => x.Base >= 7), x => Assert.True(x.Formula, $"base {x.Base}"));
    }

    [Fact]
    public void Em_decimal_batem_com_os_33_primeiros_da_A108551()
    {
        var (termos, soma, hash) = Medidas.ImpressaoAte36();
        Assert.Equal(33, termos);
        Assert.Equal(Juiz.OeisSoma33, soma);
        Assert.Equal(Juiz.OeisHash33, hash);
    }

    [Fact]
    public void Os_ciclos_das_bases_de_2_a_7()
    {
        var l = Medidas.CiclosAte(7);
        Assert.Equal("10 -> 11 -> 02", l[0].NaoFixos.Single().ToString());
        Assert.Equal("200 -> 201 -> 111 -> 030", l[1].NaoFixos.Single().ToString());
        Assert.Empty(l[2].NaoFixos);
        Assert.Empty(l[3].NaoFixos);
        Assert.Equal("311100 -> 230100", l[4].NaoFixos.Single().ToString());
        Assert.Equal("4110100 -> 3300100 -> 4102000", l[5].NaoFixos.Single().ToString());
        Assert.Equal(new[] { 1, 1, 5, 6, 6, 6 }, l.Select(x => x.MaiorCauda));
    }

    [Fact]
    public void De_8_a_30_so_o_ponto_fixo_e_o_par_e_cauda_7()
    {
        var l = Medidas.CiclosAte(30).Where(x => x.Base >= 8).ToList();
        Assert.Equal(23, l.Count);
        Assert.All(l, x => Assert.True(Medidas.SoFormulas(x), $"base {x.Base}"));
        Assert.All(l, x => Assert.Equal(7, x.MaiorCauda));
    }
}
