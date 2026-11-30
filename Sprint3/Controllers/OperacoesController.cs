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
    public class OperacoesController : ControllerBase
    {
        private readonly OperacaoBancariaService _operacaoService;

        public OperacoesController(OperacaoBancariaService operacaoService)
        {
            _operacaoService = operacaoService;
        }

        private int ObterClienteIdToken() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("depositar")]
        public async Task<IActionResult> Depositar([FromBody] MovimentacaoRequest request)
        {
            try
            {
                var contaAtualizada = await _operacaoService.DepositarAsync(ObterClienteIdToken(), request);
                return Ok(contaAtualizada);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPost("sacar")]
        public async Task<IActionResult> Sacar([FromBody] MovimentacaoRequest request)
        {
            try
            {
                var contaAtualizada = await _operacaoService.SacarAsync(ObterClienteIdToken(), request);
                return Ok(contaAtualizada);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPost("transferir")]
        public async Task<IActionResult> Transferir([FromBody] TransferenciaRequest request)
        {
            try
            {
                await _operacaoService.TransferirAsync(ObterClienteIdToken(), request);
                return Ok(new { mensagem = "Transferência concluída com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpGet("extrato/{contaId:int}")]
        public async Task<IActionResult> ConsultarExtrato(int contaId)
        {
            try
            {
                var extrato = await _operacaoService.ConsultarExtratoAsync(ObterClienteIdToken(), contaId);
                return Ok(extrato);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}
