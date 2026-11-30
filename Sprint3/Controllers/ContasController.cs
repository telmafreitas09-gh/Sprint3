using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContasController : ControllerBase
    {
        private readonly ContaService _contaService;

        public ContasController(ContaService contaService)
        {
            _contaService = contaService;
        }

        private int ObterClienteIdToken() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> AbrirConta([FromBody] AbrirContaRequest request)
        {
            try
            {
                var conta = await _contaService.AbrirContaAsync(ObterClienteIdToken(), request);
                return Ok(conta);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpGet("minhas")]
        public async Task<IActionResult> ListarMinhasContas()
        {
            var contas = await _contaService.ListarContasDoClienteAsync(ObterClienteIdToken());
            return Ok(contas);
        }
    }
}
