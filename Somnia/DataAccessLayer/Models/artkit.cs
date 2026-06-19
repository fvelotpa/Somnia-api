using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco componenti di articolo Kit
/// </summary>
[PrimaryKey("ak_codart", "ak_riga", "codditt")]
[Table("artkit")]
public partial class artkit
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. articolo padre kit
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ak_codart { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ak_riga { get; set; }

    /// <summary>
    /// cod. componente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ak_codfigli { get; set; } = null!;

    /// <summary>
    /// unità misura tecnica
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ak_unmis { get; set; } = null!;

    /// <summary>
    /// quantità di impiegi in colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ak_colli { get; set; }

    /// <summary>
    /// unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ak_ump { get; set; } = null!;

    /// <summary>
    /// quantità di impiego in ump
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ak_quant { get; set; }

    /// <summary>
    /// descr. figlio (se ak_codfigli =&apos;D&apos;)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ak_desfigli { get; set; }
}
