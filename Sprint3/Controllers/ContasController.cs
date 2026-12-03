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

        [HttpGet("todas")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ListarTodasContas()
        {
            var contas = await _contaService.ListarTodasContasAsync();
            return Ok(contas);
        }

        [HttpGet("minhas")]
        public async Task<IActionResult> ListarMinhasContas()
        {
            var contas = await _contaService.ListarContasDoClienteAsync(ObterClienteIdToken());
            return Ok(contas);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> AtualizarConta(int id, [FromBody] AtualizarContaRequest request)
        {
            try
            {
                var atualizada = await _contaService.AtualizarContaAsync(id, ObterClienteIdToken(), request);
                return Ok(atualizada);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { erro = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoverConta(int id)
        {
            try
            {
                await _contaService.RemoverContaAsync(id, ObterClienteIdToken());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { erro = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}