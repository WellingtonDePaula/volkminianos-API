using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolkminianosAPI.Domain.Services;
using VolkminianosAPI.DTOs.Favorito;
using VolkminianosAPI.Extensions;

namespace VolkminianosAPI.Controllers {
    [ApiController]
    [Authorize]
    [Route("api/favoritos/rotas")]
    public class RotaFavoritaController : ControllerBase {
        private readonly IRotaFavoritaService _service;

        public RotaFavoritaController(IRotaFavoritaService service) {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RotaFavoritaDto>>> ObterMinhasAsync() {
            var rotas = await _service.ObterDoUsuarioAsync(User.ObterUsuarioId());
            return Ok(rotas);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<RotaFavoritaDto>> ObterPorIdAsync(int id) {
            var rota = await _service.ObterPorIdAsync(User.ObterUsuarioId(), id);
            if (rota == null) {
                return NotFound(new { mensagem = "Rota favorita não encontrada." });
            }
            return Ok(rota);
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarAsync([FromBody] CriarRotaFavoritaDto dto) {
            try {
                var rota = await _service.AdicionarAsync(User.ObterUsuarioId(), dto);
                return CreatedAtAction(nameof(ObterPorIdAsync), new { id = rota.Id }, rota);
            } catch (ArgumentException ex) {
                return BadRequest(new { mensagem = ex.Message });
            } catch (KeyNotFoundException ex) {
                return BadRequest(new { mensagem = ex.Message });
            } catch (InvalidOperationException ex) {
                return Conflict(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> AtualizarApelidoAsync(int id, [FromBody] AtualizarRotaFavoritaDto dto) {
            bool atualizado = await _service.AtualizarApelidoAsync(User.ObterUsuarioId(), id, dto);
            if (!atualizado) {
                return NotFound(new { mensagem = "Rota favorita não encontrada." });
            }
            return NoContent();
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> RemoverAsync(int id) {
            bool removido = await _service.RemoverAsync(User.ObterUsuarioId(), id);
            if (!removido) {
                return NotFound(new { mensagem = "Rota favorita não encontrada." });
            }
            return NoContent();
        }
    }
}
