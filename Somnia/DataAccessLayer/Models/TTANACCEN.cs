using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "apc_codcesp", "apc_contoca", "apc_codcena", "apc_codcfam", "apc_tipor", "codditt")]
[Table("TTANACCEN")]
public partial class TTANACCEN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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

    [StringLength(30)]
    [Unicode(false)]
    public string? apc_descontoca { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? apc_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? apc_descfam { get; set; }

    /// <summary>
    /// tipo blank = ammortamento, P=plus M=minus
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string apc_tipor { get; set; } = null!;
}
