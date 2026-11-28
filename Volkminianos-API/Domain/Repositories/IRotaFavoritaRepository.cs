using VolkminianosAPI.Models;

namespace VolkminianosAPI.Domain.Interfaces;

public interface IRotaFavoritaRepository {
    Task<IEnumerable<RotaFavorita>> ObterPorUsuarioAsync(int usuarioId);
    // Sempre filtra pelo usuário: assim ninguém enxerga ou altera a rota de outra pessoa.
    Task<RotaFavorita?> ObterPorIdAsync(int usuarioId, int id);
    Task<bool> ExisteAsync(int usuarioId, int origemPontoId, int destinoPontoId);
    Task AdicionarAsync(RotaFavorita rota);
    void Deletar(RotaFavorita rota);
    Task<bool> SalvarMudancasAsync();
}
