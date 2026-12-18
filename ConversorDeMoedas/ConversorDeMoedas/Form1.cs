using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace ConversorDeMoedas
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Preenche as caixas de seleção (ComboBoxes)
            cmbOrigem.Items.Add("USD");
            cmbOrigem.Items.Add("BRL");

            cmbDestino.Items.Add("BRL");
            cmbDestino.Items.Add("USD");

            // Declara os valores padrão da imagem
            cmbOrigem.SelectedItem = "USD";
            cmbDestino.SelectedItem = "BRL";
        }

        private async void btnConverter_Click(object sender, EventArgs e)
        {
            // Validação de entrada havendo a substituição de vírgula por ponto para prevenir erros regionais
            string inputValor = txtBoxValor.Text.Replace(",", ".");
            if (!double.TryParse(inputValor, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
            {
                MessageBox.Show("Por favor, digite um valor numérico válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string origem = cmbOrigem?.SelectedItem?.ToString() ?? string.Empty;
            string destino = cmbDestino?.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(origem) || string.IsNullOrEmpty(destino))
            {
                MessageBox.Show("Por favor, selecione as moedas de origem e destino.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }   

            if (origem == destino)
            {
                lblResultado.Text = $"$ {valor:F2} {destino}";
                lblInfoTaxa.Text = "Taxa de Câmbio: 1 para 1";
                return;
            }

            try
            {
                btnConverter.Enabled = false; // Desabilita o botão durante a conversão
                btnConverter.Text = "Processando...";

                // Chamada à API
                string url = $"https://economia.awesomeapi.com.br/last/{origem}-{destino}";
                string response = await client.GetStringAsync(url);
                JObject json = JObject.Parse(response);

                string pair = $"{origem}{destino}";
                string bidString = json[pair]?["bid"]?.ToString() ?? string.Empty;
                string dataString = json[pair]?["create_date"]?.ToString() ?? "Data indisponível";

                // Operações e formatação
                if (!double.TryParse(bidString, NumberStyles.Any, CultureInfo.InvariantCulture, out double taxa))
                {
                    MessageBox.Show("A API não retornou uma cotação válida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double resultado = valor * taxa;

                // Update da UI conforme o layout empregado
                string simbolo = destino == "BRL" ? "R$" : "$";
                lblResultado.Text = $"{simbolo} {resultado.ToString("F2", CultureInfo.InvariantCulture)} {destino}";
                lblInfoTaxa.Text = $"Taxa de Câmbio Atual: 1 {origem} = {taxa.ToString("F4", CultureInfo.InvariantCulture)} {destino}\n" +
                                   $"Atualizado em: {dataString}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar com a API responsável pela conversão.\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConverter.Enabled = true;
                btnConverter.Text = "CONVERTER";
            }
        }
    }
}
