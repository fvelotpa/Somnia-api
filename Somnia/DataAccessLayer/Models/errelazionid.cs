using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Definizione relazione campi
/// </summary>
[PrimaryKey("erd_erlid", "erd_campoprinc")]
[Table("errelazionid")]
public partial class errelazionid
{
    /// <summary>
    /// Progressivo relazione (da errelazioni)
    /// </summary>
    [Key]
    public int erd_erlid { get; set; }

    /// <summary>
    /// Campo principale della relazione
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string erd_campoprinc { get; set; } = null!;

    /// <summary>
    /// Campo collegato nella relazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string erd_camposec { get; set; } = null!;

    /// <summary>
    /// Ignora la relazione se il campo è uguale al valore di default del database
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erd_escdefdb { get; set; } = null!;

    /// <summary>
    /// Valore per ignorare la relazione (valido solo se erd_escdefdb = &apos;N&apos;)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? erd_escvalore { get; set; }
}
