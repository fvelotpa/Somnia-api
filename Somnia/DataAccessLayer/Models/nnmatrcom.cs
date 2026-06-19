using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parco installato matricole, componenti impianto
/// </summary>
[PrimaryKey("rlc_codart", "rlc_matric", "rlc_riga", "codditt")]
[Table("nnmatrcom")]
public partial class nnmatrcom
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod articolo del prodotto/impianto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rlc_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio dell&apos;impianto
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string rlc_matric { get; set; } = null!;

    /// <summary>
    /// riga progressivo
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rlc_riga { get; set; }

    /// <summary>
    /// cod articolo figlio (D= descrittivo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rlc_codfigl { get; set; } = null!;

    /// <summary>
    /// descr. figlio (descrittivo, per art. D)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rlc_desart { get; set; }

    /// <summary>
    /// qta del figlio (def. = 1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rlc_quant { get; set; }

    /// <summary>
    /// matricola del figlio (facoltativo)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rlc_matricf { get; set; }

    /// <summary>
    /// note (es. spiegazione perchè non è più in uso)
    /// </summary>
    [Unicode(false)]
    public string? rlc_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rlc_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string rlc_opnome { get; set; } = null!;
}
