namespace VolkminianosAPI.DTOs.Favorito;

public class PontoFavoritoDto {
    public int Id { get; set; }
    public int PontoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Endereco { get; set; }
    public int BairroId { get; set; }
    public string BairroNome { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public bool PontoTuristico { get; set; }
    public string? Descricao { get; set; }
    // Se o admin desativar o ponto depois, o front pode mostrar o favorito como indisponível.
    public bool Ativo { get; set; }
    public DateTime FavoritadoEm { get; set; }
}
