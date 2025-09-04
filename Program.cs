using System.Globalization;
using sistema_hospedagem_bootcamp.Models;

List<Pessoa> hospedes = new List<Pessoa>();
Reserva reserva = new Reserva();
bool menu = true;

while (menu)
{
    Console.WriteLine("Bem-vindo ao Sistema de Hospedagem!");

    Console.WriteLine("Primeiro, faremos o cadastros dos hóspedes. Quantos hóspedes vão se hospedar?");
    int numHospedes = int.Parse(Console.ReadLine());

    for (int i = 1; i <= numHospedes; i++)
    {
        Console.WriteLine($"Insira o nome do hóspede N°{i}");
        string nome = Console.ReadLine();
        Console.WriteLine($"Agora insira o sobrenome do hóspede N°{i}");
        string sobrenome = Console.ReadLine();

        Pessoa hospede = new Pessoa(nome, sobrenome);
        hospedes.Add(hospede);
    }

    Console.WriteLine("Agora, cadastraremos sua suíte. Insira as informações da sua suíte abaixo!");
    Console.WriteLine("Qual o Tipo da sua Suíte? (Standard ou Premium)");
    string tipoSuite = Console.ReadLine();
    Console.WriteLine("Agora insira a capacidade da sua suíte");
    int capacidade = int.Parse(Console.ReadLine());
    Console.WriteLine("Por fim, insira o valor da diária dessa suíte");
    decimal valorDiaria = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

    Suite suite = new Suite(tipoSuite, capacidade, valorDiaria);

    Console.WriteLine("Por quantos dias você ficará nessa suíte?");
    int diasReservados = int.Parse(Console.ReadLine());

    reserva.DiasReservados = diasReservados;

    reserva.CadastrarSuite(suite);

    reserva.CadastrarHospedes(hospedes);

    Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
    Console.WriteLine($"Sua estadia terá o valor total de {reserva.CalcularValorDiaria():C}");

    Console.WriteLine("Deseja sair? (S / N)");
    string opcao = Console.ReadLine().ToUpper();

    if (opcao == "S")
    {
        menu = false;
    }
    else
    {
        menu = true;
    }

}






