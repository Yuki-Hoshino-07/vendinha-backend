using Microsoft.AspNetCore.Mvc;
using Vendinha.Models;
using Vendinha.Negocio;

namespace Vendinha.Api.Controllers
{
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly VendinhaNegocio _negocio;

        public ClientesController(VendinhaNegocio negocio)
        {
            _negocio = negocio;
        }

        [HttpGet]
        public IActionResult Listar(string? nome, int pagina = 1)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { mensagem = "Informe uma página válida, a partir de 1." });
            var resultado = _negocio.Listar(nome, pagina, out int total);
            if (resultado == null)
                return BadRequest(new { mensagem = "Informe uma página válida, a partir de 1." });
            return Ok(new { pagina, tamanhoPagina = 10, totalClientes = total,
                totalPaginas = total == 0 ? 0 : (total - 1) / 10 + 1, clientes = resultado });
        }

        [HttpGet("{id:int}")]
        public IActionResult Obter(int id)
        {
            var cliente = _negocio.Obter(id);
            if (cliente == null)
                return NotFound(new { mensagem = "Cliente não encontrado." });
            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult Criar([FromBody] Cliente? dados)
        {
            if (dados == null)
                return BadRequest(new { mensagem = "Informe um cliente em JSON válido." });
            var cliente = _negocio.Salvar(dados, out var erros);
            if (cliente == null)
                return UnprocessableEntity(erros);
            return CreatedAtAction(nameof(Obter), new { id = cliente.Id }, cliente);
        }

        [HttpPut("{id:int}")]
        public IActionResult Atualizar(int id, [FromBody] Cliente? dados)
        {
            if (dados == null)
                return BadRequest(new { mensagem = "Informe um cliente em JSON válido." });
            if (_negocio.Obter(id) == null)
                return NotFound(new { mensagem = "Cliente não encontrado." });
            var cliente = _negocio.Salvar(dados, out var erros, id);
            if (cliente == null)
                return UnprocessableEntity(erros);
            return Ok(cliente);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Excluir(int id)
        {
            if (!_negocio.Excluir(id))
                return NotFound(new { mensagem = "Cliente não encontrado." });
            return NoContent();
        }
        [HttpGet("{clienteId:int}/dividas")]
        public IActionResult ListarDividas(int clienteId)
        {
            var dividas = _negocio.ListarDividas(clienteId);
            if (dividas == null)
                return NotFound(new { mensagem = "Cliente não encontrado." });
            return Ok(dividas);
        }

        [HttpPost("{clienteId:int}/dividas")]
        public IActionResult CriarDivida(int clienteId, [FromBody] Divida? dados)
        {
            if (dados == null)
                return BadRequest(new { mensagem = "Informe uma dívida em JSON válido." });
            var divida = _negocio.CriarDivida(clienteId, dados.Valor, out var erros);
            if (divida == null)
                return UnprocessableEntity(erros);
            return CreatedAtAction(nameof(ListarDividas), new { clienteId }, divida);
        }

        [HttpPatch("{clienteId:int}/dividas/{dividaId:int}/pagamento")]
        public IActionResult PagarDivida(int clienteId, int dividaId)
        {
            var divida = _negocio.PagarDivida(clienteId, dividaId);
            if (divida == null)
                return NotFound(new { mensagem = "Dívida não encontrada para este cliente." });
            return Ok(divida);
        }
    }
}
