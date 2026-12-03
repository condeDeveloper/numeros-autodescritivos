using System.Diagnostics;
using Conde.Autodescritivos;

if (args.Length == 0)
{
    Console.WriteLine("medidor <fixos B|ciclos B|juiz B|tudo>");
    return 1;
}

int N(int i, int padrao) => args.Length > i ? int.Parse(args[i]) : padrao;
int falhas = 0;

switch (args[0])
{
    case "fixos": Fixos(N(1, 36)); break;
    case "ciclos": Ciclos(N(1, 40)); break;
    case "juiz": JuizContraParticoes(N(1, 7)); break;
    case "tudo": Fixos(36); Ciclos(60); JuizContraParticoes(8); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
return falhas == 0 ? 0 : 1;

void Fixos(int b)
{
    Console.WriteLine($"autodescritivos de cada base, de 2 ate {b}");
    foreach (var l in Medidas.FixosAte(b))
    {
        string lista = l.Fixos.Count == 0 ? "nenhum" : string.Join(", ", l.Fixos.Select(Descricao.Escreve));
        Console.WriteLine($"   base {l.Base,2}: {lista}{(l.Base >= 7 ? (l.Formula ? "   (a formula, e so ela)" : "   NAO E SO A FORMULA") : "")}");
        if (l.Base >= 7 && !l.Formula) falhas++;
    }
    if (b >= 36)
    {
        var (termos, soma, hash) = Medidas.ImpressaoAte36();
        bool bate = termos == 33 && soma == Juiz.OeisSoma33 && hash == Juiz.OeisHash33;
        if (!bate) falhas++;
        Console.WriteLine($"em decimal, bases 4 a 36: {termos} numeros; contra os 33 primeiros da A108551: {(bate ? "bate" : "NAO BATE")}");
    }
}

void Ciclos(int b)
{
    var t = Stopwatch.StartNew();
    Console.WriteLine($"ciclos do mapa de descrever (D(x)[i] = quantos i ha em x), base 2 ate {b}");
    Console.WriteLine("base  fixos  pares  maiores  maior cauda   os ciclos que nao sao ponto fixo");
    var linhas = Medidas.CiclosAte(b);
    foreach (var l in linhas)
        Console.WriteLine($"{l.Base,4}  {l.Fixos,5}  {l.Pares,5}  {l.Maiores,7}  {l.MaiorCauda,11}   {(l.Base <= 30 ? string.Join("  |  ", l.NaoFixos) : "")}");
    var foraDaFormula = linhas.Where(l => l.Base >= 8 && !Medidas.SoFormulas(l)).Select(l => l.Base).ToList();
    if (foraDaFormula.Count > 0) falhas++;
    Console.WriteLine($"bases de 8 a {b} em que os ciclos sao so o ponto fixo e o par das formulas: {linhas.Count(l => l.Base >= 8) - foraDaFormula.Count} de {linhas.Count(l => l.Base >= 8)}{(foraDaFormula.Count > 0 ? "; fora: " + string.Join(", ", foraDaFormula) : "")}");
    Console.WriteLine($"({t.Elapsed.TotalSeconds:F1} s)");
}

void JuizContraParticoes(int b)
{
    var t = Stopwatch.StartNew();
    Console.WriteLine($"juiz: todo numero de b algarismos e o grafo inteiro de D, base 2 ate {b}");
    for (int x = 2; x <= b; x++)
    {
        var bruta = Juiz.FixosPorForcaBruta(x).Select(Descricao.Escreve).ToList();
        var busca = Descricao.Fixos(x).Select(Descricao.Escreve).ToList();
        var tamJuiz = Juiz.TamanhosDosCiclos(x);
        var tamBusca = Descricao.Ciclos(x).ciclos.Select(c => c.Tamanho).OrderBy(z => z).ToList();
        bool bate = bruta.SequenceEqual(busca) && tamJuiz.SequenceEqual(tamBusca);
        if (!bate) falhas++;
        Console.WriteLine($"   base {x}: forca bruta [{string.Join(", ", bruta)}], ciclos do grafo inteiro [{string.Join(", ", tamJuiz)}]: {(bate ? "bate" : "NAO BATE")}");
    }
    var base10 = Medidas.FixosAte(10).Where(l => l.Base >= 4).SelectMany(l => l.Fixos.Select(f => long.Parse(Descricao.Escreve(f)))).OrderBy(z => z).ToArray();
    bool a138480 = base10.SequenceEqual(Juiz.OeisBase10);
    if (!a138480) falhas++;
    Console.WriteLine($"   escritos em base 10, de 4 a 10 algarismos, contra a A138480: {(a138480 ? "bate" : "NAO BATE")}");
    Console.WriteLine($"({t.Elapsed.TotalSeconds:F1} s)");
}
