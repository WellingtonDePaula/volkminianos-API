using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VolkminianosAPI.Models;

public class PontoFavorito {
    [Key]
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public int PontoId { get; set; }
    [ForeignKey(nameof(PontoId))]
    public Ponto? Ponto { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
