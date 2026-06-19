using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "pr_codtpmo", "pr_codling", "pr_nsollec", "codditt")]
[Table("TTPREIMOD")]
public partial class TTPREIMOD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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

    [StringLength(20)]
    [Unicode(false)]
    public string? pr_desling { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? pr_destpmo { get; set; }
}
