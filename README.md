# numeros-autodescritivos

Os números autodescritivos em C# (.NET 8), sem dependência nenhuma: todos, em toda base de
2 a 36, e todos os ciclos do mapa "descrever" até a base 60, conferidos por um juiz que
testa todo número e anda o grafo inteiro.

## O que é

Na base b, um número de b algarismos é **autodescritivo** quando o primeiro algarismo conta
quantos zeros ele tem, o segundo quantos uns, e assim por diante. O da base 10:

```
6 2 1 0 0 0 1 0 0 0
0 1 2 3 4 5 6 7 8 9      <- posição

seis zeros, dois uns, um dois, um seis
```

O **mapa de descrever** leva qualquer vetor `x` de b posições no vetor que conta `x`:
`D(x)[i]` é quantas posições de `x` valem `i`. Um autodescritivo é um ponto fixo, `D(x) = x`.
E se não for fixo, o que acontece quando se descreve a descrição, várias vezes seguidas?

## Os quatro achados

- **As bases 2, 3 e 6 não têm nenhum; a 4 tem dois; da 7 à 36, exatamente um.** Na base 4
  são 1210 e 2020, na 5 é 21200, e de 7 em diante é sempre o da fórmula `(b-4) 2 1 0...0 1 0 0 0`.
  Em decimal, os 33 batem com os 33 primeiros da A108551.
- **Da base 8 até a 60, o mapa de descrever tem exatamente dois ciclos.** Um é o
  autodescritivo; o outro é um par que se descreve mutuamente, também por fórmula:
  `(b-4) 3 0...0 1 0 0` e `(b-3) 1 0 1 0...0 1 0 0 0`. Na base 10: 6300000100 descreve
  7101001000, que descreve 6300000100.
- **A base 7 é a única com um ciclo de três.** 4110100 descreve 3300100, que descreve
  4102000, que volta a 4110100. A base 6 não tem autodescritivo, só o par 311100 e 230100.
- **Da base 8 até a 60, qualquer partição cai num ciclo em no máximo 7 passos.** O vetor
  das contagens de qualquer número, posto em ordem, é uma partição de b; começando de cada
  uma das 966.467 partições de 60, o mapa nunca precisa de mais de 7 descrições.

## Os autodescritivos

| base | autodescritivos |
|---|---|
| 2 | nenhum |
| 3 | nenhum |
| 4 | 1210, 2020 |
| 5 | 21200 |
| 6 | nenhum |
| 7 | 3211000 |
| 8 | 42101000 |
| 10 | 6210001000 |
| 16 | C210000000001000 |
| 36 | W21000000000000000000000000000001000 |

Acima de 9 os algarismos vão de A a Z, como em hexadecimal.

## Os ciclos

| base | pontos fixos | pares | ciclos maiores | maior cauda | o que não é ponto fixo |
|---|---|---|---|---|---|
| 2 | 0 | 0 | 1 | 1 | 10 → 11 → 02 |
| 3 | 0 | 0 | 1 | 1 | 200 → 201 → 111 → 030 |
| 4 | 2 | 0 | 0 | 5 | - |
| 5 | 1 | 0 | 0 | 6 | - |
| 6 | 0 | 1 | 0 | 6 | 311100 ↔ 230100 |
| 7 | 1 | 0 | 1 | 6 | 4110100 → 3300100 → 4102000 |
| 8 | 1 | 1 | 0 | 7 | 43000100 ↔ 51011000 |
| 10 | 1 | 1 | 0 | 7 | 6300000100 ↔ 7101001000 |
| 8 a 60 | 1 | 1 | 0 | 7 | o par da fórmula |

Nas bases 2 e 3 o ciclo passa por um vetor com um "algarismo" igual à base (02, 030): ele
existe como vetor de contagens, mas não como número.

## Por que dá para ir até 60

`D(x)` só depende de quantas vezes cada valor aparece em `x`, não da ordem. Então `D(D(x))`
só depende da partição de b formada pelas contagens de `x`. Todo vetor de um ciclo é
`D(D(alguma coisa))`, e começando de cada partição de b, descrevendo até repetir, todos os
ciclos aparecem. A base 60 tem 966.467 partições, contra 61^60 vetores.

## O juiz

`Juiz.cs` não sabe o que é partição. Para os autodescritivos ele testa todo número de b
algarismos na base b, um por um. Para os ciclos, numera **todo** vetor de b posições com
valores de 0 a b (são `(b+1)^b`; na base 8, 43.046.721), calcula o seguinte de cada um e
acha os ciclos do grafo inteiro pelo método das três cores. Até a base 8, os dois jeitos
acham os mesmos autodescritivos e os mesmos tamanhos de ciclo. Escritos em base 10, os de 4
a 10 algarismos batem com a A138480.

## O que as medidas me corrigiram

Nada quebrou. Os autodescritivos, os ciclos e a OEIS bateram na primeira rodada. A fórmula do
par eu li na tabela da base 8 à 30; ela virou um teste que confere as 53 bases de 8 a 60, e
a bateria também tem casos de cabeça (o 6210001000 se descreve, o 0210 vira 2110) para não
depender de um juiz que nunca discordou.

## Rodar

```bash
dotnet test testes/Autodescritivos.Testes/Autodescritivos.Testes.csproj -c Release --filter "Category!=Pesado"
dotnet test testes/Autodescritivos.Testes/Autodescritivos.Testes.csproj -c Release --filter "Category=Pesado"
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- fixos 36
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- ciclos 40
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz 7
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- tudo   # ciclos até 60, juiz na base 8
```

## Mapa

| arquivo | o que faz |
|---|---|
| `src/Autodescritivos/Descricao.cs` | o mapa, as partições, os ciclos, as duas fórmulas |
| `src/Autodescritivos/Juiz.cs` | força bruta nos números e no grafo inteiro, a OEIS |
| `src/Autodescritivos/Medidas.cs` | as tabelas por base |
| `ferramentas/Medidor` | imprime as tabelas deste README |
| `testes/Autodescritivos.Testes/MedidasTestes.cs` | os números acima, presos |

31 testes (29 na bateria rápida e 2 pesados). MIT.
