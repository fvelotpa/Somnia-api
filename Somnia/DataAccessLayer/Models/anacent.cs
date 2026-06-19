using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ripartiz. costi per centro linea
/// </summary>
[PrimaryKey("anc_conto", "anc_contoca", "anc_codcena", "anc_codcfam", "codditt")]
[Table("anacent")]
public partial class anacent
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// conto cg
    /// </summary>
    [Key]
    public int anc_conto { get; set; }

    /// <summary>
    /// conto ca
    /// </summary>
    [Key]
    public int anc_contoca { get; set; }

    /// <summary>
    /// cod. centro ca
    /// </summary>
    [Key]
    public short anc_codcena { get; set; }

    /// <summary>
    /// cod. linea-famiglia
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string anc_codcfam { get; set; } = null!;

    /// <summary>
    /// percentuale di attribuzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal anc_perc { get; set; }

    /// <summary>
    /// cod. divisione CA dc
    /// </summary>
    public short anc_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio CA dc
    /// </summary>
    public int anc_codstab { get; set; }

    /// <summary>
    /// cod cliente CA dc
    /// </summary>
    public int anc_codcli { get; set; }
}
