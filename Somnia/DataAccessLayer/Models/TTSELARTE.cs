using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Articoli
/// </summary>
[PrimaryKey("ae_codartf", "ae_forn", "ae_codmarc", "codditt", "instid")]
[Table("TTSELARTE")]
public partial class TTSELARTE
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo del fornitore
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string ae_codartf { get; set; } = null!;

    /// <summary>
    /// Codice Fornitore (business)
    /// </summary>
    [Key]
    public int ae_forn { get; set; }

    /// <summary>
    /// Cod. marca/marchio
    /// </summary>
    [Key]
    public short ae_codmarc { get; set; }
}
