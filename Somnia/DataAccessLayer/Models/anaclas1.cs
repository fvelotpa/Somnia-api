using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione clienti\fornitori 1
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_tipo1")]
[Table("anaclas1")]
public partial class anaclas1
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Anagrafica
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla1 { get; set; } = null!;

    /// <summary>
    /// Tipo Classificazione Anagrafica
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string acl_tipo1 { get; set; } = null!;

    /// <summary>
    /// Descrizione Classificazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla1 { get; set; }

    /// <summary>
    /// Note Classificazione
    /// </summary>
    [Unicode(false)]
    public string? acl_note1 { get; set; }

    /// <summary>
    /// Immagine Classificazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acl_gif1 { get; set; }
}
