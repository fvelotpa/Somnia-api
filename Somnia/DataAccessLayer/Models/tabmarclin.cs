using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Descriz. marche in lingua
/// </summary>
[PrimaryKey("codditt", "tl_codmarc", "tl_codling")]
[Table("tabmarclin")]
public partial class tabmarclin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice marca
    /// </summary>
    [Key]
    public short tl_codmarc { get; set; }

    /// <summary>
    /// Codice lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descrizione marca
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_desmarc { get; set; }

    /// <summary>
    /// Note classificazione
    /// </summary>
    [Unicode(false)]
    public string? tl_note { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tl_ultagg { get; set; }
}
