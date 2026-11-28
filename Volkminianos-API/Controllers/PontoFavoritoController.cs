using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolkminianosAPI.Domain.Services;
using VolkminianosAPI.DTOs.Favorito;
using VolkminianosAPI.Extensions;

namespace VolkminianosAPI.Controllers {
    // Todos os endpoints valem para o usuário LOGADO (id vem do token), seja comum ou admin.
    [ApiController]
    [Authorize]
    [Route("api/favoritos/pontos")]
    public class PontoFavoritoController : ControllerBase {
        private readonly IPontoFavoritoService _service;

        public PontoFavoritoController(IPontoFavoritoService service) {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PontoFavoritoDto>>> ObterMeusAsync() {
            var favoritos = await _service.ObterDoUsuarioAsync(User.ObterUsuarioId());
            return Ok(favoritos);
        }

        [HttpPost("{pontoId:int:min(1)}")]
        public async Task<IActionResult> AdicionarAsync(int pontoId) {
            try {
                var favorito = await _service.AdicionarAsync(User.ObterUsuarioId(), pontoId);
                return CreatedAtAction(nameof(ObterMeusAsync), favorito);
            } catch (KeyNotFoundException ex) {
                return NotFound(new { mensagem = ex.Message });
            } catch (InvalidOperationException ex) {
                return Conflict(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{pontoId:int:min(1)}")]
        public async Task<IActionResult> RemoverAsync(int pontoId) {
            bool removido = await _service.RemoverAsync(User.ObterUsuarioId(), pontoId);
            if (!removido) {
                return NotFound(new { mensagem = "Este ponto não está nos seus favoritos." });
            }
            return NoContent();
        }
    }
}
