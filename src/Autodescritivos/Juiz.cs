using System.Numerics;

namespace Conde.Autodescritivos;

/// <summary>
/// O juiz nao sabe o que e particao. Ele numera TODO vetor de b posicoes com valores de 0 a b
/// ((b + 1)^b vetores), calcula o seguinte de cada um contando de novo, e acha os ciclos do grafo
/// inteiro pelo metodo das tres cores. Para os autodescritivos, testa todo numero de b
/// algarismos na base b, um por um.
/// </summary>
public static class Juiz
{
    /// <summary>Todo numero de b algarismos (primeiro diferente de zero) que se descreve.</summary>
    public static List<int[]> FixosPorForcaBruta(int b)
    {
        var r = new List<int[]>();
        var x = new int[b];
        long total = (long)Math.Pow(b, b);
        for (long n = 0; n < total; n++)
        {
            long m = n;
            for (int i = b - 1; i >= 0; i--) { x[i] = (int)(m % b); m /= b; }
            if (x[0] == 0) continue;
            bool ok = true;
            for (int i = 0; i < b && ok; i++)
            {
                int conta = 0;
                for (int j = 0; j < b; j++) if (x[j] == i) conta++;
                if (conta != x[i]) ok = false;
            }
            if (ok) r.Add((int[])x.Clone());
        }
        return r;
    }

    /// <summary>Os tamanhos de todos os ciclos do grafo inteiro de D na base b (vetores com valores 0..b).</summary>
    public static List<int> TamanhosDosCiclos(int b)
    {
        int lado = b + 1;
        long total = (long)Math.Pow(lado, b);
        if (total > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(b));
        var seguinte = new int[total];
        var x = new int[b];
        var conta = new int[b];
        for (int n = 0; n < total; n++)
        {
            int m = n;
            for (int i = b - 1; i >= 0; i--) { x[i] = m % lado; m /= lado; }
            Array.Clear(conta);
            foreach (int v in x) if (v < b) conta[v]++;
            int cod = 0;
            foreach (int c in conta) cod = cod * lado + c;
            seguinte[n] = cod;
        }
        var cor = new byte[total]; // 0 branco, 1 no caminho atual, 2 resolvido
        var tamanhos = new List<int>();
        for (int s = 0; s < total; s++)
        {
            if (cor[s] != 0) continue;
            int v = s;
            while (cor[v] == 0) { cor[v] = 1; v = seguinte[v]; }
            if (cor[v] == 1)
            {
                int t = 1;
                for (int w = seguinte[v]; w != v; w = seguinte[w]) t++;
                tamanhos.Add(t);
            }
            for (int w = s; cor[w] == 1; w = seguinte[w]) cor[w] = 2;
        }
        tamanhos.Sort();
        return tamanhos;
    }

    /// <summary>A108551, os 33 primeiros termos (bases 4 a 36): soma e hash (valor mod 2^61 - 1, base 1000003).</summary>
    public static readonly BigInteger OeisSoma33 = BigInteger.Parse("95721841049953168853009830706767394805671297976258333428");
    public const long OeisHash33 = 1_131_475_529_961_673_163;

    /// <summary>A138480 ate 10 algarismos: os autodescritivos escritos em base 10.</summary>
    public static readonly long[] OeisBase10 = { 1210, 2020, 21200, 3211000, 42101000, 521001000, 6210001000 };

    public static long Hash(IEnumerable<BigInteger> valores)
    {
        BigInteger m = (BigInteger.One << 61) - 1, h = 0;
        foreach (var v in valores) h = (h * 1_000_003 + v % m) % m;
        return (long)h;
    }
}
