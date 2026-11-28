using Microsoft.EntityFrameworkCore;
using VolkminianosAPI.Domain.Interfaces;
using VolkminianosAPI.Domain.Services;
using VolkminianosAPI.DTOs.Favorito;
using VolkminianosAPI.Models;

namespace VolkminianosAPI.Infrastructure.Services;

public class PontoFavoritoService : IPontoFavoritoService {
    private readonly IPontoFavoritoRepository _repository;
    private readonly IPontoRepository _pontoRepository;

    public PontoFavoritoService(IPontoFavoritoRepository repository, IPontoRepository pontoRepository) {
        _repository = repository;
        _pontoRepository = pontoRepository;
    }

    public async Task<IEnumerable<PontoFavoritoDto>> ObterDoUsuarioAsync(int usuarioId) {
        var favoritos = await _repository.ObterPorUsuarioAsync(usuarioId);
        return favoritos.Select(MapearParaDto);
    }

    public async Task<PontoFavoritoDto> AdicionarAsync(int usuarioId, int pontoId) {
        // Ponto inativo é tratado como inexistente: o usuário comum não deveria nem enxergá-lo.
        Ponto? ponto = await _pontoRepository.ObterPorIdAsync(pontoId);
        if (ponto is null || !ponto.Ativo) {
            throw new KeyNotFoundException("Ponto não encontrado.");
        }

        if (await _repository.ObterAsync(usuarioId, pontoId) is not null) {
            throw new InvalidOperationException("Este ponto já está nos seus favoritos.");
        }

        await _repository.AdicionarAsync(new PontoFavorito {
            UsuarioId = usuarioId,
            PontoId = pontoId
        });

        try {
            await _repository.SalvarMudancasAsync();
        } catch (DbUpdateException) {
            // Duas requisições simultâneas passam pela checagem acima; o índice único do banco barra a segunda.
            throw new InvalidOperationException("Este ponto já está nos seus favoritos.");
        }

        // Recarrega para trazer o bairro junto.
        PontoFavorito criado = (await _repository.ObterAsync(usuarioId, pontoId))!;
        return MapearParaDto(criado);
    }

    public async Task<bool> RemoverAsync(int usuarioId, int pontoId) {
        PontoFavorito? favorito = await _repository.ObterAsync(usuarioId, pontoId);
        if (favorito is null) {
            return false;
        }

        _repository.Deletar(favorito);
        await _repository.SalvarMudancasAsync();
        return true;
    }

    private static PontoFavoritoDto MapearParaDto(PontoFavorito favorito) {
        Ponto ponto = favorito.Ponto!;
        return new PontoFavoritoDto {
            Id = favorito.Id,
            PontoId = ponto.Id,
            Nome = ponto.Nome,
            Endereco = ponto.Endereco,
            BairroId = ponto.BairroId,
            BairroNome = ponto.Bairro?.Nome ?? string.Empty,
            Latitude = ponto.Latitude,
            Longitude = ponto.Longitude,
            PontoTuristico = ponto.PontoTuristico,
            Descricao = ponto.Descricao,
            Ativo = ponto.Ativo,
            FavoritadoEm = favorito.CriadoEm
        };
    }
}
