using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace netdemo20252.Models;


[Table("t_planta")]
public class Planta
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }

    [Required]
    [StringLength(100)]
    public string Origen { get; set; }

    [StringLength(100)]
    public string Especie { get; set; }

    public double? AlturaMaxima { get; set; } // en metros

    [StringLength(500)]
    public string Notas { get; set; }

    [Url]
    public string ImagenUrl { get; set; }
}