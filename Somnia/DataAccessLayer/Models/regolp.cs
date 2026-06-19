using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Restrizioni scelte valori chiave
/// </summary>
[PrimaryKey("inr_codconf", "inr_codchip", "inr_valchip", "codditt")]
[Table("regolp")]
public partial class regolp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. art. indefinito
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string inr_codconf { get; set; } = null!;

    /// <summary>
    /// cod. chiave percorso
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string inr_codchip { get; set; } = null!;

    /// <summary>
    /// valore chiave
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string inr_valchip { get; set; } = null!;

    /// <summary>
    /// valido (sempre N, evidenzia quelli non validi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string inr_valido { get; set; } = null!;
}
