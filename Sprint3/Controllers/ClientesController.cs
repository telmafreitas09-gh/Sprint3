using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Services;

namespace Sprint3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClientesController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistrarClienteRequest request)
        {
            try
            {
                var criado = await _clienteService.RegistrarAsync(request);
                return CreatedAtAction(nameof(Registrar), new { id = criado.Id }, criado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var auth = await _clienteService.AutenticarAsync(request);
                return Ok(auth);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Atualizar([FromBody] AtualizarClienteRequest request)
        {
            try
            {
                var clienteId = ObterClienteIdAutenticado();
                var atualizado = await _clienteService.AtualizarAsync(clienteId, request);
                return Ok(atualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> Remover()
        {
            try
            {
                var clienteId = ObterClienteIdAutenticado();
                await _clienteService.RemoverAsync(clienteId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }

        private int ObterClienteIdAutenticado()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var clienteId))
                throw new UnauthorizedAccessException("Token inválido ou expirado.");

            return clienteId;
        }
    }
}