using System;
using System.Collections.Generic;

class JogoDaForca
{
    // Constante de tentativas
    const int TENTATIVAS = 6;

    // Lista de palavras possíveis
    static readonly string[] palavras = {
        "INGLATERRA", "BRAZIL", "ALEMANHA", "JAPAO", "CANADA",
        "PORTUGAL", "ESPANHA", "CONGO", "IRAQUE", "COREIA DO SUL"
    };

    static string palavraSecreta;
    static char[] estadoAtual;
    static HashSet<char> letrasUsadas;
    static int tentativasRestantes;

    static void Main()
    {
        bool jogarNovamente = true;

        while (jogarNovamente)
        {
            InicializarJogo();
            ExecutarJogo();

            Console.Write("\nDeseja jogar novamente? (S/N): ");
            string resposta = Console.ReadLine().Trim().ToUpper();
            jogarNovamente = (resposta == "S");
        }
    }

    // Inicializa variáveis do jogo
    static void InicializarJogo()
    {
        Random rnd = new Random();
        palavraSecreta = palavras[rnd.Next(palavras.Length)];
        estadoAtual = new string('_', palavraSecreta.Length).ToCharArray();
        letrasUsadas = new HashSet<char>();
        tentativasRestantes = TENTATIVAS;
    }

    // Loop principal
    static void ExecutarJogo()
    {
        while (tentativasRestantes > 0 && !PalavraCompleta())
        {
            ExibirEstado();
            char letra = LerLetra();
            ProcessarTentativa(letra);
        }

        if (PalavraCompleta())
        {
            Console.WriteLine("\n🎉 Vitória! A palavra era: " + palavraSecreta);
            Console.WriteLine("Você cometeu " + (TENTATIVAS - tentativasRestantes) + " erros.");
        }
        else
        {
            ExibirForca();
            Console.WriteLine("\n💀 Derrota! A palavra correta era: " + palavraSecreta);
        }
    }

    // Exibe estado atual da palavra e letras usadas
    static void ExibirEstado()
    {
        Console.WriteLine("\nPalavra: " + string.Join(" ", estadoAtual));
        Console.WriteLine("Letras usadas: " + string.Join(", ", letrasUsadas));
        Console.WriteLine("Tentativas restantes: " + tentativasRestantes);
        ExibirForca();
    }

    // Lê e valida entrada do usuário
    static char LerLetra()
    {
        while (true)
        {
            try
            {
                Console.Write("\nDigite uma letra: ");
                string entrada = Console.ReadLine().Trim().ToUpper();

                if (entrada.Length != 1 || !char.IsLetter(entrada[0]))
                {
                    Console.WriteLine("⚠️ Entrada inválida! Digite apenas UMA letra.");
                    continue;
                }

                char letra = entrada[0];

                if (letrasUsadas.Contains(letra))
                {
                    Console.WriteLine("⚠️ Você já tentou essa letra!");
                    continue;
                }

                return letra;
            }
            catch (Exception)
            {
                Console.WriteLine("⚠️ Erro na entrada. Tente novamente.");
            }
        }
    }

    // Processa tentativa do jogador
    static void ProcessarTentativa(char letra)
    {
        letrasUsadas.Add(letra);

        if (palavraSecreta.Contains(letra))
        {
            for (int i = 0; i < palavraSecreta.Length; i++)
            {
                if (palavraSecreta[i] == letra)
                    estadoAtual[i] = letra;
            }
            Console.WriteLine("✅ Boa! A letra existe na palavra.");
        }
        else
        {
            tentativasRestantes--;
            Console.WriteLine("❌ Errou! Tentativas restantes: " + tentativasRestantes);
        }
    }

    // Verifica se a palavra foi completada
    static bool PalavraCompleta()
    {
        return new string(estadoAtual) == palavraSecreta;
    }

    // Desenha a forca conforme erros
    static void ExibirForca()
    {
        int erros = TENTATIVAS - tentativasRestantes;
        string[] forca = {
            "\n +---+\n |   |\n     |\n     |\n     |\n     |\n=======",
            "\n +---+\n |   |\n O   |\n     |\n     |\n     |\n=======",
            "\n +---+\n |   |\n O   |\n |   |\n     |\n     |\n=======",
            "\n +---+\n |   |\n O   |\n |   |\n/    |\n     |\n=======",
            "\n +---+\n |   |\n O   |\n |   |\n/ \\  |\n     |\n=======",
            "\n +---+\n |   |\n O   |\n/|   |\n/ \\  |\n     |\n=======",
            "\n +---+\n |   |\n O   |\n/|\\  |\n/ \\  |\n     |\n======="
        };

        Console.WriteLine(forca[erros]);
    }
}