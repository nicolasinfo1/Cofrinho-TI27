namespace Cofrinho_TI27.Core
{
    
        public class ResultadoSaque
        {
            public decimal SaldoAtual { get; set; }
            public decimal Taxa { get; set; }
            public decimal TotalDebitado { get; set; }
            public decimal ValorLiquido { get; set;  }
        }
    

    // essa classe é responsável por gerenciar as operações relacionadas ao cofrinho, como adicionar moedas, calcular o total, etc.
    public class CofrinhoService
    {
        public static decimal Depositar(decimal valor, decimal saldo)
        {
            return saldo + valor;
        }

        public static ResultadoSaque Sacar(decimal valor, decimal saldo)
        {
            if (valor <= 0)
                throw new InvalidOperationException("O valor do saque deve ser maior que zero."); // validação para garantir que o valor do saque seja positivo

            decimal taxa = 0m; // inicializa a variável de taxa como zero

            // Regra da taxa: acima de R$ 100 cobra 2%
            if (valor > 100m)
            {
                taxa = valor * 0.02m; // 2% de taxa
            }

            // taxa “dentro” do valor
            decimal totalDebitado = valor;
            decimal valorLiquido = valor - taxa;

            if (totalDebitado > saldo)  // verifica se o total a ser debitado excede o saldo disponível
                throw new InvalidOperationException(
                    $"Saldo insuficiente. Valor: {valor:C} + Taxa: {taxa:C}."
                );  // se o total a ser debitado for maior que o saldo, lança uma exceção informando o valor do saque e a taxa

            return new ResultadoSaque
            {
                SaldoAtual = saldo - totalDebitado, // calcula o novo saldo subtraindo o total debitado do saldo atual
                Taxa = taxa, // retorna a taxa aplicada no saque
                TotalDebitado = totalDebitado // retorna o resultado do saque, incluindo o novo saldo e a taxa aplicada
            };
        }
    }
}
