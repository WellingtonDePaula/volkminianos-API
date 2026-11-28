using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VolkminianosAPI.Models;

// "Rota" = um trecho que o usuário repete: ponto de origem -> ponto de destino.
// O valor da tarifa NÃO é guardado aqui: é buscado na hora, para nunca ficar desatualizado.
public class RotaFavorita {
    [Key]
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public int OrigemPontoId { get; set; }
    [ForeignKey(nameof(OrigemPontoId))]
    public Ponto? Origem { get; set; }

    public int DestinoPontoId { get; set; }
    [ForeignKey(nameof(DestinoPontoId))]
    public Ponto? Destino { get; set; }

    [MaxLength(100)]
    public string? Apelido { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
