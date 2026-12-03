using Conde.Autodescritivos;

namespace Conde.Autodescritivos.Testes;

public class JuizTestes
{
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void A_forca_bruta_e_as_particoes_acham_os_mesmos_autodescritivos(int b)
    {
        var bruta = Juiz.FixosPorForcaBruta(b).Select(Descricao.Escreve);
        var busca = Descricao.Fixos(b).Select(Descricao.Escreve);
        Assert.Equal(bruta, busca);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void O_grafo_inteiro_e_as_particoes_acham_os_mesmos_ciclos(int b)
    {
        var juiz = Juiz.TamanhosDosCiclos(b);
        var busca = Descricao.Ciclos(b).ciclos.Select(c => c.Tamanho).OrderBy(x => x);
        Assert.Equal(juiz, busca);
    }

    [Fact]
    public void Escritos_em_base_10_batem_com_a_A138480()
    {
        var base10 = Medidas.FixosAte(10).Where(l => l.Base >= 4)
            .SelectMany(l => l.Fixos.Select(f => long.Parse(Descricao.Escreve(f)))).OrderBy(x => x);
        Assert.Equal(Juiz.OeisBase10, base10);
    }
}
