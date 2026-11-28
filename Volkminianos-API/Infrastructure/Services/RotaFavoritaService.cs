using Microsoft.EntityFrameworkCore;
using VolkminianosAPI.Domain.Interfaces;
using VolkminianosAPI.Domain.Services;
using VolkminianosAPI.DTOs.Favorito;
using VolkminianosAPI.Models;

namespace VolkminianosAPI.Infrastructure.Services;

public class RotaFavoritaService : IRotaFavoritaService {
    private readonly IRotaFavoritaRepository _repository;
    private readonly IPontoRepository _pontoRepository;
    private readonly ITarifaRepository _tarifaRepository;

    public RotaFavoritaService(
        IRotaFavoritaRepository repository,
        IPontoRepository pontoRepository,
        ITarifaRepository tarifaRepository) {
        _repository = repository;
        _pontoRepository = pontoRepository;
        _tarifaRepository = tarifaRepository;
    }

    public async Task<IEnumerable<RotaFavoritaDto>> ObterDoUsuarioAsync(int usuarioId) {
        var rotas = await _repository.ObterPorUsuarioAsync(usuarioId);

        // Várias rotas podem cruzar o mesmo par de bairros: consulta cada par uma única vez.
        // (Sequencial de propósito: o DbContext não aceita duas consultas ao mesmo tempo.)
        var cacheTarifas = new Dictionary<(int, int), decimal?>();
        var resultado = new List<RotaFavoritaDto>();
        foreach (RotaFavorita rota in rotas) {
            resultado.Add(await MapearParaDtoAsync(rota, cacheTarifas));
        }
        return resultado;
    }

    public async Task<RotaFavoritaDto?> ObterPorIdAsync(int usuarioId, int id) {
        RotaFavorita? rota = await _repository.ObterPorIdAsync(usuarioId, id);
        return rota is null ? null : await MapearParaDtoAsync(rota, new Dictionary<(int, int), decimal?>());
    }

    public async Task<RotaFavoritaDto> AdicionarAsync(int usuarioId, CriarRotaFavoritaDto dto) {
        if (dto.OrigemPontoId == dto.DestinoPontoId) {
            throw new ArgumentException("A origem e o destino precisam ser pontos diferentes.");
        }

        await ObterPontoAtivoOuFalharAsync(dto.OrigemPontoId, "origem");
        await ObterPontoAtivoOuFalharAsync(dto.DestinoPontoId, "destino");

        if (await _repository.ExisteAsync(usuarioId, dto.OrigemPontoId, dto.DestinoPontoId)) {
            throw new InvalidOperationException("Esta rota já está nos seus favoritos.");
        }

        var rota = new RotaFavorita {
            UsuarioId = usuarioId,
            OrigemPontoId = dto.OrigemPontoId,
            DestinoPontoId = dto.DestinoPontoId,
            Apelido = NormalizarApelido(dto.Apelido)
        };

        await _repository.AdicionarAsync(rota);

        try {
            await _repository.SalvarMudancasAsync();
        } catch (DbUpdateException) {
            throw new InvalidOperationException("Esta rota já está nos seus favoritos.");
        }

        // Recarrega para trazer os nomes dos pontos e bairros.
        RotaFavorita criada = (await _repository.ObterPorIdAsync(usuarioId, rota.Id))!;
        return await MapearParaDtoAsync(criada, new Dictionary<(int, int), decimal?>());
    }

    public async Task<bool> AtualizarApelidoAsync(int usuarioId, int id, AtualizarRotaFavoritaDto dto) {
        RotaFavorita? rota = await _repository.ObterPorIdAsync(usuarioId, id);
        if (rota is null) {
            return false;
        }

        rota.Apelido = NormalizarApelido(dto.Apelido);
        // Não usamos o retorno do Salvar: ele é false quando o apelido enviado é igual ao atual.
        await _repository.SalvarMudancasAsync();
        return true;
    }

    public async Task<bool> RemoverAsync(int usuarioId, int id) {
        RotaFavorita? rota = await _repository.ObterPorIdAsync(usuarioId, id);
        if (rota is null) {
            return false;
        }

        _repository.Deletar(rota);
        await _repository.SalvarMudancasAsync();
        return true;
    }

    private async Task ObterPontoAtivoOuFalharAsync(int pontoId, string papel) {
        Ponto? ponto = await _pontoRepository.ObterPorIdAsync(pontoId);
        if (ponto is null || !ponto.Ativo) {
            throw new KeyNotFoundException($"Ponto de {papel} não encontrado.");
        }
    }

    private static string? NormalizarApelido(string? apelido) {
        return string.IsNullOrWhiteSpace(apelido) ? null : apelido.Trim();
    }

    private async Task<RotaFavoritaDto> MapearParaDtoAsync(RotaFavorita rota, Dictionary<(int, int), decimal?> cacheTarifas) {
        Ponto origem = rota.Origem!;
        Ponto destino = rota.Destino!;

        // A tarifa é guardada com o par ordenado (menor id, maior id); ver TarifaService.
        (int menor, int maior) par = origem.BairroId <= destino.BairroId
            ? (origem.BairroId, destino.BairroId)
            : (destino.BairroId, origem.BairroId);

        if (!cacheTarifas.TryGetValue(par, out decimal? valor)) {
            Tarifa? tarifa = await _tarifaRepository.ObterPorBairrosAsync(par.menor, par.maior);
            valor = tarifa?.Valor;
            cacheTarifas[par] = valor;
        }

        return new RotaFavoritaDto {
            Id = rota.Id,
            Apelido = rota.Apelido,
            OrigemPontoId = origem.Id,
            OrigemPontoNome = origem.Nome,
            OrigemBairro = origem.Bairro?.Nome ?? string.Empty,
            DestinoPontoId = destino.Id,
            DestinoPontoNome = destino.Nome,
            DestinoBairro = destino.Bairro?.Nome ?? string.Empty,
            Valor = valor,
            CriadoEm = rota.CriadoEm
        };
    }
}
