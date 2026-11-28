using Microsoft.EntityFrameworkCore;
using VolkminianosAPI.Context;
using VolkminianosAPI.Domain.Interfaces;
using VolkminianosAPI.Models;

namespace VolkminianosAPI.Infrastructure.Repositories;

public class PontoFavoritoRepository : IPontoFavoritoRepository {
    private readonly AppDbContext _context;

    public PontoFavoritoRepository(AppDbContext context) {
        _context = context;
    }

    public async Task<IEnumerable<PontoFavorito>> ObterPorUsuarioAsync(int usuarioId) {
        return await _context.PontosFavoritos!
            .AsNoTracking()
            .Include(f => f.Ponto).ThenInclude(p => p!.Bairro)
            .Where(f => f.UsuarioId == usuarioId)
            .OrderByDescending(f => f.CriadoEm)
            .ToListAsync();
    }

    // Com rastreamento porque o service pode remover.
    public async Task<PontoFavorito?> ObterAsync(int usuarioId, int pontoId) {
        return await _context.PontosFavoritos!
            .Include(f => f.Ponto).ThenInclude(p => p!.Bairro)
            .FirstOrDefaultAsync(f => f.UsuarioId == usuarioId && f.PontoId == pontoId);
    }

    public async Task AdicionarAsync(PontoFavorito favorito) {
        await _context.PontosFavoritos!.AddAsync(favorito);
    }

    public void Deletar(PontoFavorito favorito) {
        _context.PontosFavoritos!.Remove(favorito);
    }

    public async Task<bool> SalvarMudancasAsync() {
        return await _context.SaveChangesAsync() > 0;
    }
}
