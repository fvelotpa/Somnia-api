using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "br_id", "br_progr", "br_datreg", "br_numreg", "br_riga")]
[Table("bancricon")]
[Index("codditt", "br_progr", Name = "bancricon_key2")]
[Index("codditt", "br_datreg", "br_numreg", "br_riga", Name = "bancricon_key3")]
public partial class bancricon
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// ID Riconciliazione
    /// </summary>
    [Key]
    public int br_id { get; set; }

    /// <summary>
    /// Progressivo movimento bancario
    /// </summary>
    [Key]
    public long br_progr { get; set; }

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime br_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    [Key]
    public int br_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int br_riga { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? br_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? br_opnome { get; set; }
}
