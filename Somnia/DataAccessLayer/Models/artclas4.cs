using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione articoli 4
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_codcla2", "acl_codcla3", "acl_codcla4")]
[Table("artclas4")]
public partial class artclas4
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articoli 1
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla1 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articoli 2
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla2 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articoli 3
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla3 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articoli 4
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla4 { get; set; } = null!;

    /// <summary>
    /// Descrizione classificazione 4
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla4 { get; set; }

    /// <summary>
    /// Note classificazione 4
    /// </summary>
    [Unicode(false)]
    public string? acl_note4 { get; set; }

    /// <summary>
    /// Nome file immagine
    /// </summary>
    [StringLength(50)]
    public string? acl_gif4 { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public int acl_ordin4 { get; set; }
}
