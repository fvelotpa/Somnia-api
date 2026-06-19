using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe voci di preventivazione
/// </summary>
[PrimaryKey("codditt", "tbk_codivpr", "tbk_riga")]
[Table("ivprkit")]
public partial class ivprkit
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. voce preventivazione
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tbk_codivpr { get; set; } = null!;

    /// <summary>
    /// Progressivo riga
    /// </summary>
    [Key]
    public int tbk_riga { get; set; }

    /// <summary>
    /// Codice componente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tbk_codart { get; set; }

    /// <summary>
    /// Cod. articolo (libero)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tbk_codartlib { get; set; }

    /// <summary>
    /// Descrizione 
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tbk_desartlib { get; set; }

    /// <summary>
    /// Unità misura tecnica
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tbk_unmis { get; set; }

    /// <summary>
    /// Quantità di impiego in colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? tbk_colli { get; set; }

    /// <summary>
    /// Unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tbk_ump { get; set; } = null!;

    /// <summary>
    /// Quantità di impiego in ump
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tbk_quant { get; set; }
}
