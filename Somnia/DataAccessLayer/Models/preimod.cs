using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Preimposatzione modelli per stampe su word
/// </summary>
[PrimaryKey("pr_codtpmo", "pr_codling", "pr_nsollec", "codditt")]
[Table("preimod")]
public partial class preimod
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. tipo modello
    /// </summary>
    [Key]
    public short pr_codtpmo { get; set; }

    /// <summary>
    /// cod. lingua del destinatario
    /// </summary>
    [Key]
    public short pr_codling { get; set; }

    /// <summary>
    /// numero sollecito
    /// </summary>
    [Key]
    public short pr_nsollec { get; set; }

    /// <summary>
    /// nome modello (percorso completo)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string pr_pathmod { get; set; } = null!;

    /// <summary>
    /// nome modello (percorso webness)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string pr_pathmodw { get; set; } = null!;
}
