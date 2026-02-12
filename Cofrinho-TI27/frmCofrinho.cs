using Cofrinho_TI27.Core;

namespace Cofrinho_TI27
{
    public partial class frmCofrinho : Form
    {
        private decimal saldo = 0;// variável para armazenar o saldo atual do cofrinho
        private decimal valorSacar = 0;// variável para armazenar o valor a ser sacado do cofrinho
        private decimal valorDepositar = 0;// variável para armazenar o valor a ser depositado no cofrinho
        private bool saldoVisivel = false;// variável para verificar se o saldo está visível ou oculto
        public frmCofrinho()
        {
            InitializeComponent();
        }

        // evento de clique do botão "Saldo" para mostrar ou ocultar o saldo do cofrinho
        private void btnSaldo_Click(object sender, EventArgs e)
        {
            if (!saldoVisivel)
            {
                lblSaldo.Text = saldo.ToString("C"); // mostra
                saldoVisivel = true;
            }
            else
            {
                lblSaldo.Text = "R$: ••••••"; // esconde (ou deixa vazio "")
                saldoVisivel = false;
            }
        }

        // evento de clique do botão "Sacar" para realizar o saque do cofrinho
        private void btnSacar_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtValorSaque.Text, out valorSacar)) // tenta converter o valor digitado para decimal
            {
               try
                {
                    // calcula a taxa NO UI só pra avisar o usuário (mesma regra)
                    decimal taxa = 0m;
                    if (valorSacar > 100m)
                        taxa = valorSacar * 0.02m;

                    // se tiver taxa, pede confirmação
                    if (taxa > 0)
                    {
                        var confirmar = MessageBox.Show(
                            $"Este saque terá uma taxa de {taxa:C} (2%).\n" +
                            $"Você receberá {(valorSacar - taxa):C}.\n\n" +
                            "Deseja continuar?",
                            "Confirmar saque",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );  // exibe uma mensagem de confirmação informando a taxa e o valor líquido que o usuário receberá, e pergunta se deseja continuar

                        if (confirmar == DialogResult.No)
                        {
                            // usuário cancelou
                            txtValorSaque.Clear();
                            return;
                        }   // se o usuário escolher "Não", cancela o saque
                    }


                    var resultado = CofrinhoService.Sacar(valorSacar, saldo); // chama o método Sacar do serviço para realizar o saque e obter o resultado, que inclui o novo saldo
                    saldo = resultado.SaldoAtual; // atualiza o saldo com o valor retornado pelo serviço
                    lblSaldo.Text = saldo.ToString("C"); // atualiza o rótulo do saldo para mostrar o novo saldo formatado como moeda

                    txtValorSaque.Clear(); // limpa o visor

                    // calcula a taxa NO UI só pra mostrar (sem mexer no Core)
                    if (valorSacar > 100m)
                        taxa = valorSacar * 0.02m;

                    // calcula o valor líquido que o usuário receberá após a dedução da taxa
                    decimal liquido = valorSacar - taxa;

                    // exibe uma mensagem informando o valor sacado, a taxa aplicada e o valor líquido recebido, todos formatados como moeda
                    MessageBox.Show(
                        $"Valor bruto solicitado: {valorSacar:C}\n" +
                        $"Taxa de saque: {taxa:C}\n" +
                        $"Valor líquido recebido: {liquido:C}"
                    );

                }
                catch // se o valor for inválido (negativo ou maior que o saldo), exibe uma mensagem de erro
                {
                    txtValorSaque.Clear(); // limpa o visor
                    MessageBox.Show("Valor de saque inválido. Verifique o saldo disponível.");
                }
            }
            else // se a conversão falhar (valor não numérico), exibe uma mensagem de erro
            {
                txtValorSaque.Clear(); // limpa o visor
                MessageBox.Show("Por favor, insira um valor numérico válido para saque.");
            }
            
        }

        // evento de clique do botão "Depositar" para realizar o depósito no cofrinho
        private void btnDepositar_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtValorDepositar.Text, out valorDepositar)) // tenta converter o valor digitado para decimal
            {
                if (valorDepositar > 0) // verifica se o valor é positivo
                {
                    saldo = CofrinhoService.Depositar(valorDepositar, saldo); // atualiza o saldo somando o valor depositado
                    lblSaldo.Text = saldo.ToString("C"); // atualiza o rótulo do saldo para mostrar o novo saldo formatado como moeda

                    txtValorDepositar.Clear(); // limpa o visor

                    MessageBox.Show($"Você depositou {valorDepositar:C} no cofrinho."); // exibe uma mensagem informando o valor depositado formatado como moeda
                }
                else
                {
                    txtValorDepositar.Clear(); // limpa o visor
                    MessageBox.Show("Valor de depósito inválido. Insira um valor positivo."); // se o valor for inválido (negativo ou zero), exibe uma mensagem de erro
                }
            }
            else
            {
                txtValorDepositar.Clear(); // limpa o visor
                MessageBox.Show("Por favor, insira um valor numérico válido para depósito."); // se a conversão falhar (valor não numérico), exibe uma mensagem de erro
            }
        }

    }
}
