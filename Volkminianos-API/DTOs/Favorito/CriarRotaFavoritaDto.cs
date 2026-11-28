using System.ComponentModel.DataAnnotations;

namespace VolkminianosAPI.DTOs.Favorito;

public class CriarRotaFavoritaDto {
    [Range(1, int.MaxValue, ErrorMessage = "Informe um ponto de origem válido.")]
    public int OrigemPontoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe um ponto de destino válido.")]
    public int DestinoPontoId { get; set; }

    [MaxLength(100, ErrorMessage = "O apelido deve ter no máximo 100 caracteres.")]
    public string? Apelido { get; set; }
}
