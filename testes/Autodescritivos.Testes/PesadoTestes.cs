using Conde.Autodescritivos;

namespace Conde.Autodescritivos.Testes;

/// <summary>Os casos de minutos: rodam so no job 'pesado' do CI.</summary>
[Trait("Category", "Pesado")]
public class PesadoTestes
{
    [Fact]
    public void De_8_a_60_so_o_ponto_fixo_e_o_par_e_cauda_7()
    {
        var l = Medidas.CiclosAte(60).Where(x => x.Base >= 8).ToList();
        Assert.Equal(53, l.Count);
        Assert.All(l, x => Assert.True(Medidas.SoFormulas(x), $"base {x.Base}"));
        Assert.All(l, x => Assert.Equal(7, x.MaiorCauda));
    }

    [Fact]
    public void Na_base_8_o_juiz_ve_o_grafo_inteiro()
    {
        Assert.Equal(new[] { "42101000" }, Juiz.FixosPorForcaBruta(8).Select(Descricao.Escreve));
        Assert.Equal(new[] { 1, 2 }, Juiz.TamanhosDosCiclos(8));
    }
}
