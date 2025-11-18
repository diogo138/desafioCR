using DesafioCR.Entities;
using System.Globalization;

namespace DesafioCR
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tela de cadastro:");
            Console.Write("Digite o nome do cliente:");
            string nome = Console.ReadLine();
            Console.Write("Digite o sobrenome do cliente:");
            string sobrenome = Console.ReadLine();
            Console.Write("Digite o RG do cliente (somente números):");
            string rg = Console.ReadLine();
            Console.Write("Digite a data de nascimento do cliente (formato DD/MM/AAAA):");
            string dataNascimentoInput = Console.ReadLine();
            DateTime dataNascimento;
            while (!DateTime.TryParseExact(dataNascimentoInput, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataNascimento))
            {
                Console.Write("Data inválida! Por favor, digite a data de nascimento no formato DD/MM/AAAA:");
                dataNascimentoInput = Console.ReadLine();
            }

            try
            {
                Cliente novoCliente = new Cliente(nome, sobrenome, rg, dataNascimento);
                Console.WriteLine("Cliente cadastrado com sucesso!");
                Console.WriteLine("Busque o cliente cadastrado pelo RG:");
                Console.Write("Digite o RG do cliente (somente números):");
                string rgBusca = Console.ReadLine();
                if (rgBusca == novoCliente.RG)
                {
                    Console.WriteLine("Cliente encontrado:");
                    Console.WriteLine(novoCliente.ToString());
                }
                else
                {
                    Console.WriteLine("Cliente não encontrado.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro ao cadastrar cliente: {ex.Message}");
            }

        }
    }
}