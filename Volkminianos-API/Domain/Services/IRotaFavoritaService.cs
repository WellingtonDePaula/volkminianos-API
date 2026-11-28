using VolkminianosAPI.DTOs.Favorito;

namespace VolkminianosAPI.Domain.Services;

public interface IRotaFavoritaService {
    Task<IEnumerable<RotaFavoritaDto>> ObterDoUsuarioAsync(int usuarioId);
    Task<RotaFavoritaDto?> ObterPorIdAsync(int usuarioId, int id);
    Task<RotaFavoritaDto> AdicionarAsync(int usuarioId, CriarRotaFavoritaDto dto);
    Task<bool> AtualizarApelidoAsync(int usuarioId, int id, AtualizarRotaFavoritaDto dto);
    Task<bool> RemoverAsync(int usuarioId, int id);
}
