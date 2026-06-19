using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ripartiz. costi  cespiti per centro/linea
/// </summary>
[PrimaryKey("codditt", "apc_codcesp", "apc_contoca", "apc_codcena", "apc_codcfam", "apc_tipor", "apc_coddivi", "apc_codstab", "apc_codcli")]
[Table("anaccen")]
public partial class anaccen
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cespite
    /// </summary>
    [Key]
    public int apc_codcesp { get; set; }

    /// <summary>
    /// Conto CA
    /// </summary>
    [Key]
    public int apc_contoca { get; set; }

    /// <summary>
    /// cod. centro c.a.
    /// </summary>
    [Key]
    public short apc_codcena { get; set; }

    /// <summary>
    /// cod. linea c.a.
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string apc_codcfam { get; set; } = null!;

    /// <summary>
    /// percentuale di ripartizione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apc_perc { get; set; }

    /// <summary>
    /// tipo blank = ammortamento, P=plus M=minus
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string apc_tipor { get; set; } = null!;

    /// <summary>
    /// cod. divisione CA dc
    /// </summary>
    [Key]
    public short apc_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio CA dc
    /// </summary>
    [Key]
    public int apc_codstab { get; set; }

    /// <summary>
    /// cod cliente CA dc
    /// </summary>
    [Key]
    public int apc_codcli { get; set; }

    [ForeignKey("apc_codcesp, codditt")]
    [InverseProperty("anaccens")]
    public virtual anacesp anacesp { get; set; } = null!;
}
