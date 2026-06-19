using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Promozioni e retrocessioni (Q)
/// </summary>
[PrimaryKey("pr_codclaq", "pr_codlivq", "codditt")]
[Table("promrec")]
public partial class promrec
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. classe q. di partenza
    /// </summary>
    [Key]
    public short pr_codclaq { get; set; }

    /// <summary>
    /// cod. livello collaudo di partenza
    /// </summary>
    [Key]
    public short pr_codlivq { get; set; }

    /// <summary>
    /// cod. classe q. di promozione
    /// </summary>
    public short pr_codclaqpr { get; set; }

    /// <summary>
    /// cod. livello collaudo di promozione
    /// </summary>
    public short pr_codlivqpr { get; set; }

    /// <summary>
    /// cod. classe q. di retrocessione
    /// </summary>
    public short pr_codclaqre { get; set; }

    /// <summary>
    /// cod. livello collaudo diretrocessione
    /// </summary>
    public short pr_codlivqre { get; set; }
}
