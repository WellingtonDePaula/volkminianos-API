using VolkminianosAPI.DTOs.Favorito;

namespace VolkminianosAPI.Domain.Services;

public interface IPontoFavoritoService {
    Task<IEnumerable<PontoFavoritoDto>> ObterDoUsuarioAsync(int usuarioId);
    Task<PontoFavoritoDto> AdicionarAsync(int usuarioId, int pontoId);
    Task<bool> RemoverAsync(int usuarioId, int pontoId);
}
