using VolkminianosAPI.Models;

namespace VolkminianosAPI.Domain.Interfaces;

public interface IPontoFavoritoRepository {
    Task<IEnumerable<PontoFavorito>> ObterPorUsuarioAsync(int usuarioId);
    Task<PontoFavorito?> ObterAsync(int usuarioId, int pontoId);
    Task AdicionarAsync(PontoFavorito favorito);
    void Deletar(PontoFavorito favorito);
    Task<bool> SalvarMudancasAsync();
}
