using System.Numerics;

namespace Conde.Autodescritivos;

/// <summary>Um ciclo do mapa de descrever, na base b: os vetores, na ordem em que um descreve o seguinte.</summary>
public sealed record Ciclo(int Base, List<int[]> Vetores)
{
    public int Tamanho => Vetores.Count;
    public override string ToString() => string.Join(" -> ", Vetores.Select(v => Descricao.Escreve(v)));
}

/// <summary>
/// Na base b, um numero de b algarismos d0 d1 ... d(b-1) e autodescritivo quando d0 conta
/// quantos zeros ele tem, d1 quantos uns, e assim por diante. 6210001000 e o da base 10.
///
/// O mapa de descrever leva um vetor x de b posicoes no vetor que conta x: D(x)[i] e quantas
/// posicoes de x valem i. Um autodescritivo e um ponto fixo, D(x) = x. Como D(x) so depende do
/// MULTICONJUNTO dos valores de x, a imagem de D e pequena: uma por particao de b (os valores
/// de D(x) somam b, porque contam b posicoes). Entao, para achar todos os pontos fixos e todos
/// os ciclos de D, basta comecar de cada particao de b e andar ate repetir.
/// </summary>
public static class Descricao
{
    /// <summary>D(x): quantas posicoes de x valem 0, 1, ..., b - 1 (valores acima de b - 1 nao contam).</summary>
    public static int[] Descreve(int[] x)
    {
        int b = x.Length;
        var d = new int[b];
        foreach (int v in x) if (v < b) d[v]++;
        return d;
    }

    /// <summary>Os vetores de b posicoes que somam b em ordem decrescente: as particoes de b.</summary>
    public static IEnumerable<int[]> Particoes(int b)
    {
        var atual = new int[b];
        IEnumerable<int[]> Anda(int pos, int resto, int maximo)
        {
            if (resto == 0)
            {
                yield return (int[])atual.Clone(); // o resto das posicoes ja e zero
                yield break;
            }
            if (pos == b) yield break;
            for (int v = Math.Min(resto, maximo); v >= 1; v--)
            {
                atual[pos] = v;
                foreach (var p in Anda(pos + 1, resto - v, v)) yield return p;
                atual[pos] = 0;
            }
        }
        return Anda(0, b, b);
    }

    static string Chave(int[] v) => string.Join(",", v);

    /// <summary>
    /// Todos os ciclos de D na base b, e o maior numero de passos ate cair num ciclo comecando
    /// de uma particao de b (o vetor das contagens de qualquer numero, posto em ordem).
    /// </summary>
    public static (List<Ciclo> ciclos, int maiorCauda) Ciclos(int b)
    {
        var conhecidos = new Dictionary<string, int>(); // vetor -> indice do ciclo
        var ciclos = new List<Ciclo>();
        int maiorCauda = 0;
        foreach (var p in Particoes(b))
        {
            // o primeiro passo ja sai de p; p conta como passo 0
            var caminho = new List<int[]>();
            var posicao = new Dictionary<string, int>();
            int[] x = p;
            while (true)
            {
                string c = Chave(x);
                if (conhecidos.ContainsKey(c))
                {
                    maiorCauda = Math.Max(maiorCauda, caminho.Count);
                    break;
                }
                if (posicao.TryGetValue(c, out int i))
                {
                    var ciclo = new Ciclo(b, caminho.Skip(i).ToList());
                    foreach (var v in ciclo.Vetores) conhecidos[Chave(v)] = ciclos.Count;
                    ciclos.Add(ciclo);
                    maiorCauda = Math.Max(maiorCauda, i);
                    break;
                }
                posicao[c] = caminho.Count;
                caminho.Add(x);
                x = Descreve(x);
            }
        }
        return (ciclos, maiorCauda);
    }

    /// <summary>Os autodescritivos da base b: pontos fixos de D com o primeiro algarismo diferente de zero.</summary>
    public static List<int[]> Fixos(int b)
        => Ciclos(b).ciclos.Where(c => c.Tamanho == 1 && c.Vetores[0][0] > 0 && c.Vetores[0].All(v => v < b))
            .Select(c => c.Vetores[0]).OrderBy(v => Valor(v, b)).ToList();

    /// <summary>O numero que os algarismos formam na base b.</summary>
    public static BigInteger Valor(int[] algarismos, int b)
    {
        BigInteger r = 0;
        foreach (int a in algarismos) r = r * b + a;
        return r;
    }

    /// <summary>A formula: (b-4) 2 1 0...0 1 0 0 0, para b >= 7.</summary>
    public static int[] Formula(int b)
    {
        var v = new int[b];
        v[0] = b - 4; v[1] = 2; v[2] = 1; v[b - 4] = 1;
        return v;
    }

    /// <summary>
    /// O par que se descreve mutuamente, para b >= 8 (lido nas tabelas e conferido ate 60):
    /// X = (b-4) 3 0...0 1 0 0 (o 1 na posicao b - 3) e Y = (b-3) 1 0 1 0...0 1 0 0 0 (o ultimo 1
    /// na posicao b - 4). D(X) = Y e D(Y) = X.
    /// </summary>
    public static (int[] x, int[] y) ParDaFormula(int b)
    {
        var x = new int[b];
        x[0] = b - 4; x[1] = 3; x[b - 3] = 1;
        var y = new int[b];
        y[0] = b - 3; y[1] = 1; y[3] = 1; y[b - 4] = 1;
        return (x, y);
    }

    /// <summary>Escreve o vetor com algarismos 0-9 e A-Z (base ate 36), ou entre colchetes acima disso.</summary>
    public static string Escreve(int[] v)
        => v.All(a => a < 36)
            ? new string(v.Select(a => (char)(a < 10 ? '0' + a : 'A' + a - 10)).ToArray())
            : "[" + string.Join(" ", v) + "]";
}
