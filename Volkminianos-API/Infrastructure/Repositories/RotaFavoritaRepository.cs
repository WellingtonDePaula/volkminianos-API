using Microsoft.EntityFrameworkCore;
using VolkminianosAPI.Context;
using VolkminianosAPI.Domain.Interfaces;
using VolkminianosAPI.Models;

namespace VolkminianosAPI.Infrastructure.Repositories;

public class RotaFavoritaRepository : IRotaFavoritaRepository {
    private readonly AppDbContext _context;

    public RotaFavoritaRepository(AppDbContext context) {
        _context = context;
    }

    public async Task<IEnumerable<RotaFavorita>> ObterPorUsuarioAsync(int usuarioId) {
        return await _context.RotasFavoritas!
            .AsNoTracking()
            .Include(r => r.Origem).ThenInclude(p => p!.Bairro)
            .Include(r => r.Destino).ThenInclude(p => p!.Bairro)
            .Where(r => r.UsuarioId == usuarioId)
            .OrderByDescending(r => r.CriadoEm)
            .ToListAsync();
    }

    // Com rastreamento porque o service pode alterar o apelido ou remover.
    public async Task<RotaFavorita?> ObterPorIdAsync(int usuarioId, int id) {
        return await _context.RotasFavoritas!
            .Include(r => r.Origem).ThenInclude(p => p!.Bairro)
            .Include(r => r.Destino).ThenInclude(p => p!.Bairro)
            .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.Id == id);
    }

    public async Task<bool> ExisteAsync(int usuarioId, int origemPontoId, int destinoPontoId) {
        return await _context.RotasFavoritas!
            .AnyAsync(r => r.UsuarioId == usuarioId
                        && r.OrigemPontoId == origemPontoId
                        && r.DestinoPontoId == destinoPontoId);
    }

    public async Task AdicionarAsync(RotaFavorita rota) {
        await _context.RotasFavoritas!.AddAsync(rota);
    }

    public void Deletar(RotaFavorita rota) {
        _context.RotasFavoritas!.Remove(rota);
    }

    public async Task<bool> SalvarMudancasAsync() {
        return await _context.SaveChangesAsync() > 0;
    }
}
