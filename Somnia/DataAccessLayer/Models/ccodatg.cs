using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella con dati generali per pratiche CCIAA
/// </summary>
[PrimaryKey("codditt", "ccg_anno", "ccg_proga", "ccg_trec", "ccg_key")]
[Table("ccodatg")]
public partial class ccodatg
{
    /// <summary>
    /// Codice Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ccg_anno { get; set; }

    /// <summary>
    /// Progressivo all&apos;interno dell&apos;anno
    /// </summary>
    [Key]
    public short ccg_proga { get; set; }

    /// <summary>
    /// Tipo record
    /// </summary>
    [Key]
    public short ccg_trec { get; set; }

    /// <summary>
    /// Chiave (nome del valore)
    /// </summary>
    [Key]
    [StringLength(32)]
    [Unicode(false)]
    public string ccg_key { get; set; } = null!;

    /// <summary>
    /// Valore (sempre trattato come stringa)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ccg_val { get; set; }
}
