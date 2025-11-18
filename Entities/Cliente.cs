namespace DesafioCR.Entities
{
    public class Cliente
    {
        string Nome { get; set; }
        string Sobrenome { get; set; }
        public string RG { get; private set; }
        public DateTime DataNascimento { get; private set; }

        public Cliente(string nome, string sobrenome, string rg, DateTime dataNascimento)
        {
            Nome = nome;
            Sobrenome = sobrenome;
            RG = ValidarRG(rg);
            DataNascimento = dataNascimento;
        }

        private string ValidarRG(string rg)
        {
            string rgLimpo = new string(rg.Where(char.IsDigit).ToArray());

            if (rgLimpo.Length != 9)
            {
                throw new ArgumentException($"RG inválido! Deve conter 9 dígitos. Você digitou {rgLimpo.Length} dígitos.");
            }

            return rgLimpo;
        }

        private int CalcularIdade()
        {
            DateTime hoje = DateTime.Today;
            int idade = hoje.Year - DataNascimento.Year;
            if (DataNascimento.Date > hoje.AddYears(-idade)) idade--;
            return idade;
        }

        override public string ToString()
        {
            return $"Nome: {Nome} {Sobrenome}, RG: {RG}, Data de Nascimento: {DataNascimento:dd/MM/yyyy}, Idade: {CalcularIdade()} anos";
        }
    }
}
