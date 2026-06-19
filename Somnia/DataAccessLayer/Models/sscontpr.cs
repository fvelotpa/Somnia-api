using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Prodotti collegati al contratto di assistenza
/// </summary>
[PrimaryKey("ncp_numcontr", "ncp_codsspr", "codditt")]
[Table("sscontpr")]
public partial class sscontpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int ncp_numcontr { get; set; }

    /// <summary>
    /// Cod. prodotto
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ncp_codsspr { get; set; } = null!;

    /// <summary>
    /// id release di default (non obbl)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ncp_codssre { get; set; } = null!;

    /// <summary>
    /// id sottorelease di default (es. SP1 ) (non obbl)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ncp_codsssr { get; set; } = null!;
}
