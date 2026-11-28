namespace VolkminianosAPI.DTOs.Favorito;

public class RotaFavoritaDto {
    public int Id { get; set; }
    public string? Apelido { get; set; }

    public int OrigemPontoId { get; set; }
    public string OrigemPontoNome { get; set; } = string.Empty;
    public string OrigemBairro { get; set; } = string.Empty;

    public int DestinoPontoId { get; set; }
    public string DestinoPontoNome { get; set; } = string.Empty;
    public string DestinoBairro { get; set; } = string.Empty;

    // Tarifa de HOJE entre os bairros dos dois pontos; null se ainda não houver tarifa cadastrada.
    public decimal? Valor { get; set; }

    public DateTime CriadoEm { get; set; }
}
