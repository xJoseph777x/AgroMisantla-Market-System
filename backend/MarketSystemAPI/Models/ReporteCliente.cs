using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketSystemAPI.Models;

[Table("ReporteCliente")]
public class ReporteCliente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("idReporte")]
    public int IdReporte { get; set; }

    [Column("clienteId")]
    public int ClienteId { get; set; }

    [Column("reportadoPorId")]
    public int ReportadoPorId { get; set; }

    [Column("estadoId")]
    public int EstadoId { get; set; }

    [Column("motivo")]
    [MaxLength(100)]
    public string Motivo { get; set; } = string.Empty;

    [Column("descripcion")]
    [MaxLength(1000)]
    public string? Descripcion { get; set; }

    [Column("fechaReporte")]
    public DateTime FechaReporte { get; set; }

    [Column("fechaResolucion")]
    public DateTime? FechaResolucion { get; set; }

    // Relaciones
    [ForeignKey("ClienteId")]
    public Cliente? ClienteReportado { get; set; }

    [ForeignKey("ReportadoPorId")]
    public Usuario? UsuarioReportante { get; set; }

    [ForeignKey("EstadoId")]
    public EstadoReporte? EstadoReporte { get; set; }
}