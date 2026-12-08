using System.Net.Http.Json;
using System.Text.Json;
using Vendinha.WinForms.Models;

namespace Vendinha.WinForms
{
    public class VendinhaApi : IDisposable
    {
        private readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5080/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<PaginaClientes> ListarClientes(string nome, int pagina)
        {
            using (var resposta = await _http.GetAsync($"api/clientes?nome={Uri.EscapeDataString(nome)}&pagina={pagina}"))
            {
                await VerificarResposta(resposta);
                return await resposta.Content.ReadFromJsonAsync<PaginaClientes>()
                    ?? throw new InvalidOperationException("A API não retornou a lista de clientes.");
            }
        }

        public async Task SalvarCliente(int id, string nome, string cpf, DateOnly nascimento, string email)
        {
            var dados = new { NomeCompleto = nome, Cpf = cpf, DataNascimento = nascimento, Email = email };
            using (var resposta = id == 0
                ? await _http.PostAsJsonAsync("api/clientes", dados)
                : await _http.PutAsJsonAsync($"api/clientes/{id}", dados))
            {
                await VerificarResposta(resposta);
            }
        }

        public async Task ExcluirCliente(int id)
        {
            using (var resposta = await _http.DeleteAsync($"api/clientes/{id}"))
            {
                await VerificarResposta(resposta);
            }
        }

        public async Task<List<Divida>> ListarDividas(int clienteId)
        {
            using (var resposta = await _http.GetAsync($"api/clientes/{clienteId}/dividas"))
            {
                await VerificarResposta(resposta);
                return await resposta.Content.ReadFromJsonAsync<List<Divida>>()
                    ?? throw new InvalidOperationException("A API não retornou a lista de dívidas.");
            }
        }

        public async Task CriarDivida(int clienteId, decimal valor)
        {
            using (var resposta = await _http.PostAsJsonAsync($"api/clientes/{clienteId}/dividas", new { Valor = valor }))
            {
                await VerificarResposta(resposta);
            }
        }

        public async Task PagarDivida(int clienteId, int dividaId)
        {
            using (var resposta = await _http.PatchAsync($"api/clientes/{clienteId}/dividas/{dividaId}/pagamento", null))
            {
                await VerificarResposta(resposta);
            }
        }

        private static async Task VerificarResposta(HttpResponseMessage resposta)
        {
            if (resposta.IsSuccessStatusCode)
                return;

            string mensagem = $"A operação não foi concluída (HTTP {(int)resposta.StatusCode}).";
            string conteudo = await resposta.Content.ReadAsStringAsync();
            try
            {
                using (var documento = JsonDocument.Parse(conteudo))
                {
                    if (documento.RootElement.TryGetProperty("mensagem", out var erro))
                        mensagem = erro.GetString() ?? mensagem;
                }
            }
            catch (JsonException)
            {
                // Uma resposta de erro pode não conter JSON.
            }
            throw new InvalidOperationException(mensagem);
        }

        public void Dispose()
        {
            _http.Dispose();
        }
    }
}
