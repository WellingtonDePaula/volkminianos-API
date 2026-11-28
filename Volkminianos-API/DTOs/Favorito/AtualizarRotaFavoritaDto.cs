using System.ComponentModel.DataAnnotations;

namespace VolkminianosAPI.DTOs.Favorito;

public class AtualizarRotaFavoritaDto {
    // Vazio/nulo remove o apelido.
    [MaxLength(100, ErrorMessage = "O apelido deve ter no máximo 100 caracteres.")]
    public string? Apelido { get; set; }
}
