using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "tss_conto", "tss_codtsca")]
[Table("TTSTSS")]
public partial class TTSTSS
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cliente
    /// </summary>
    [Key]
    public int tss_conto { get; set; }

    /// <summary>
    /// Codice tipo scad.
    /// </summary>
    [Key]
    public short tss_codtsca { get; set; }

    /// <summary>
    /// data scadenza (null, prende la data dalla tabella tipi scad.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tss_datscad { get; set; }

    /// <summary>
    /// Data partenza originaria (se scadenza è diversa da null)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tss_datpart { get; set; }
}
