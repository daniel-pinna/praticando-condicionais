using System.ComponentModel;

void saldoBancario() {
    Console.Write("Digite o saldo: ");
    decimal saldo = decimal.Parse(Console.ReadLine()!);

    if (saldo == 0)
    {
        Console.WriteLine("O saldo está zerado");
    } else if (saldo > 0)
    {
        Console.WriteLine("O saldo está positivo");
    } else
    {
        Console.WriteLine("O saldo está negativo");
    }
}

void tipoProduto() {
    Console.Write("Digite o código do produto (1 ou 2): ");
    int tipoProduto = int.Parse(Console.ReadLine()!);

    if (tipoProduto == 1)
    {
        Console.WriteLine("O produto é precível");
    } else if (tipoProduto == 1) {
        Console.WriteLine("O produto não é precível");
    } else {
        Console.WriteLine("O produto é inválido");
    }
}

void avaliacaoNotas() {
    Console.Write("Informe a nota final do aluno: ");
    string input = Console.ReadLine()!;
    string inputFormatado = input.Replace('.', ',');
    double notaAluno = double.Parse(inputFormatado);

    if (notaAluno >= 9) {
        Console.WriteLine("O aluno recebeu nota A");
    } else if (notaAluno >= 7 && notaAluno < 9) {
        Console.WriteLine("O aluno recebeu nota B");
    } else if (notaAluno >= 5 && notaAluno < 7) {
        Console.WriteLine("O aluno recebeu nota C");
    } else {
     Console.WriteLine("O aluno recebeu nota D");   
    }
}

void autenticacao() {
    int senha = 42;
    int nivel = 5;

    Console.Write("Digite a senha: ");
    int senhaInformada = int.Parse(Console.ReadLine()!);

    Console.Write("Digite o nível de acesso: ");
    int nivelInformado = int.Parse(Console.ReadLine()!);


    if (senhaInformada == 42 && nivelInformado >= 5) {
        Console.WriteLine("Acesso liberado");
    } else {
        Console.WriteLine("Acesso negado");
    }
}

void classificacaoFaixaEtaria() {
    Console.Write("Digite a idade: ");
    int idade = int.Parse(Console.ReadLine()!);

    if (idade <= 12) {
        Console.WriteLine("Classificação: Infantil");
    } else if (idade > 12 && idade <= 17) {
        Console.WriteLine("Classificação: Adolescente");
    } else if (idade > 17 && idade <= 59) {
        Console.WriteLine("Classificação: Adulto");
    } else
    {
     Console.WriteLine("Classificação: Idoso");   
    }
}

void calculadora() {
    Console.Write("Informe o primeiro número: ");
    double numero1 = double.Parse(Console.ReadLine()!);

    Console.Write("Informe o segundo número: ");
    double numero2 = double.Parse(Console.ReadLine()!);

    Console.Write("Informe a operacao desejada (+, -, * ou /): ");
    string operacao = Console.ReadLine()!;

    switch(operacao)
    {
        case "+":
            Console.WriteLine("Resultado: " + (numero1 + numero2));    
            break;
        case "-":
            Console.WriteLine("Resultado: " + (numero1 - numero2));    
            break;
        case "*":
            Console.WriteLine("Resultado: " + (numero1 * numero2));    
            break;
        case "/":
            Console.WriteLine("Resultado: " + (numero1 / numero2));    
            break;
        default:
            Console.WriteLine("Operação inválida.");
            break;
    }
}

void saudacao() {
    Console.WriteLine("1 - Manhã");
    Console.WriteLine("2 - Tarde");
    Console.WriteLine("3 - Noite");

    Console.WriteLine("Que momento do dia é agora?");
    int momentoDia = int.Parse(Console.ReadLine()!);

    Console.WriteLine("Qual o seu nome?");
    string nome = Console.ReadLine()!;

    switch(momentoDia)
    {
        case 1:
            Console.WriteLine($"Bom dia, {nome}");
            break;
        case 2:
            Console.WriteLine($"Boa tarde, {nome}");
            break;
        case 3:
            Console.WriteLine($"Boa noite, {nome}");
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}

void resgateCupom() {
    Console.Write("Digite o código de recompensa (DOBRAR, CURAR, OURO, ESPECIAL): ");
    string cupom = Console.ReadLine()!;
    string itemDesbloqueado;

    itemDesbloqueado = cupom switch
    {
        "DOBRAR" => "Ganhar 2x EXP por 1 hora desbloqueado!",
        "CURAR" => "Poção de cura desbloqueado!",
        "OURO" => "1000 moedas de ouro desbloqueado!",
        "ESPECIAL" => "Item lendário desbloqueado!",
        _ => "Recompensa indisponível"
    };

    Console.WriteLine($"{itemDesbloqueado}");
}

void catalogoLivros()
{
    Console.WriteLine("Digite o código do livro: ");
    int codigo = int.Parse(Console.ReadLine());

    switch (codigo / 100)
    {
        case 1:
            Console.WriteLine("Ficção Científica");
            break;
        case 2:
            Console.WriteLine("Literatura Clássica");
            break;
        case 3:
            Console.WriteLine("Fantasia");
            break;
        case 4:
            Console.WriteLine("Romance");
            break;
        case 5:
            Console.WriteLine("Suspense/Mistério");
            break;
        case 6:
            Console.WriteLine("Não Ficção");
            break;
        case 7:
            Console.WriteLine("Biografias/Memórias");
            break;
        case 8:
            Console.WriteLine("Distopia");
            break;
        case 9:
            Console.WriteLine("Infantojuvenil");
            break;
        default:
            Console.WriteLine("Código inexistente");
            break;
    }
}

void login()
{
    string ADMIN_USER = "Admin";

    Console.WriteLine("Sistemta de Autenticação");
    Console.WriteLine("------------------------");

    Console.WriteLine("Digite seu nome de usuário: ");
    string usuario = Console.ReadLine()!;

    if (usuario == ADMIN_USER) {
        Console.WriteLine($"Bem-vindo, {usuario}!");
    } else {
        Console.WriteLine("Usuário não cadastrado.");

        Console.WriteLine("Opções disponíveis:");
        Console.WriteLine("[1] Cadastrar novo usuário");
        Console.WriteLine("[2] Acessar como convidado");
        Console.WriteLine("[3] Sair");
    
        int opcao = int.Parse(Console.ReadLine()!);
    
        switch (opcao)
        {
            case 1:
                Console.WriteLine($"Novo usuário '{usuario}' cadastrado com sucesso!");
                break;
    
            case 2:
                Console.WriteLine("Acesso concedido como convidado.");
                break;
    
            case 3:
                Console.WriteLine("Saindo do sistema...");
                Environment.Exit(0);
                break;
    
            default:
                Console.WriteLine("Opção inválida. O sistema será encerrado.");
                break;
        }
    }
}

// saldoBancario();
// tipoProduto();
// avaliacaoNotas();
// autenticacao();
// classificacaoFaixaEtaria();
// calculadora();
// saudacao();
// resgateCupom();
// catalogoLivros();
login();