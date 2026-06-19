using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione articoli 5
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_codcla2", "acl_codcla3", "acl_codcla4", "acl_codcla5")]
[Table("artclas5")]
public partial class artclas5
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
    /// Cod. classificazione articoli 5
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla5 { get; set; } = null!;

    /// <summary>
    /// Descrizione classificazione 5
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla5 { get; set; }

    /// <summary>
    /// Note classificazione 5
    /// </summary>
    [Unicode(false)]
    public string? acl_note5 { get; set; }

    /// <summary>
    /// Nome file immagine
    /// </summary>
    [StringLength(50)]
    public string? acl_gif5 { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public int acl_ordin5 { get; set; }
}
