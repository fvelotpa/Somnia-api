using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione articoli 1
/// </summary>
[PrimaryKey("codditt", "acl_codcla1")]
[Table("artclas1")]
public partial class artclas1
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
    /// Descrizione classificazione 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla1 { get; set; }

    /// <summary>
    /// Note classificazione 1
    /// </summary>
    [Unicode(false)]
    public string? acl_note1 { get; set; }

    /// <summary>
    /// Nome file immagine
    /// </summary>
    [StringLength(50)]
    public string? acl_gif1 { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public int acl_ordin1 { get; set; }
}
