using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione articoli 3
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_codcla2", "acl_codcla3")]
[Table("artclas3")]
public partial class artclas3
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
    /// Descrizione classificazione 3
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla3 { get; set; }

    /// <summary>
    /// Note classificazione 3
    /// </summary>
    [Unicode(false)]
    public string? acl_note3 { get; set; }

    /// <summary>
    /// Nome file immagine
    /// </summary>
    [StringLength(50)]
    public string? acl_gif3 { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public int acl_ordin3 { get; set; }
}
