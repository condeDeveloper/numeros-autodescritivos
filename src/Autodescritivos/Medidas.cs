using System.Numerics;

namespace Conde.Autodescritivos;

/// <summary>Uma base: os autodescritivos, e se o da formula esta entre eles.</summary>
public sealed record LinhaFixos(int Base, List<int[]> Fixos, bool Formula);

/// <summary>Uma base: quantos ciclos de cada tamanho e a maior cauda.</summary>
public sealed record LinhaCiclos(int Base, int Fixos, int Pares, int Maiores, int MaiorCauda, List<Ciclo> NaoFixos);

/// <summary>Os numeros do README.</summary>
public static class Medidas
{
    public static List<LinhaFixos> FixosAte(int maxBase)
        => Enumerable.Range(2, maxBase - 1).Select(b =>
        {
            var f = Descricao.Fixos(b);
            bool formula = b >= 7 && f.Count == 1 && f[0].SequenceEqual(Descricao.Formula(b));
            return new LinhaFixos(b, f, formula);
        }).ToList();

    public static List<LinhaCiclos> CiclosAte(int maxBase)
        => Enumerable.Range(2, maxBase - 1).Select(b =>
        {
            var (ciclos, cauda) = Descricao.Ciclos(b);
            return new LinhaCiclos(b, ciclos.Count(c => c.Tamanho == 1), ciclos.Count(c => c.Tamanho == 2),
                ciclos.Count(c => c.Tamanho > 2), cauda, ciclos.Where(c => c.Tamanho > 1).ToList());
        }).ToList();

    /// <summary>Para b >= 8: os ciclos sao exatamente o ponto fixo da formula e o par da formula?</summary>
    public static bool SoFormulas(LinhaCiclos l)
    {
        if (l.Base < 8 || l.Fixos != 1 || l.Pares != 1 || l.Maiores != 0) return false;
        var (x, y) = Descricao.ParDaFormula(l.Base);
        var par = l.NaoFixos.Single().Vetores;
        bool parOk = (par[0].SequenceEqual(x) && par[1].SequenceEqual(y)) || (par[0].SequenceEqual(y) && par[1].SequenceEqual(x));
        return parOk && Descricao.Fixos(l.Base).Single().SequenceEqual(Descricao.Formula(l.Base));
    }

    /// <summary>Os autodescritivos de 4 a 36 em decimal, em ordem: os 33 primeiros termos da A108551?</summary>
    public static (int termos, BigInteger soma, long hash) ImpressaoAte36()
    {
        var v = FixosAte(36).SelectMany(l => l.Fixos.Select(f => Descricao.Valor(f, l.Base))).OrderBy(x => x).ToList();
        return (v.Count, v.Aggregate(BigInteger.Zero, (a, x) => a + x), Juiz.Hash(v));
    }
}
