using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scadenzario di studio
/// </summary>
[PrimaryKey("codditt", "ss_conto", "ss_codtsca")]
[Table("scadsoc")]
public partial class scadsoc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cliente
    /// </summary>
    [Key]
    public int ss_conto { get; set; }

    /// <summary>
    /// Codice tipo scad.
    /// </summary>
    [Key]
    public short ss_codtsca { get; set; }

    /// <summary>
    /// data scadenza (null, prende la data dalla tabella tipi scad.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ss_datscad { get; set; }

    /// <summary>
    /// Data partenza originaria (se scadenza è diversa da null)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ss_datpart { get; set; }

    /// <summary>
    /// Importo associato alla  scadenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ss_impscad { get; set; }

    /// <summary>
    /// A carico di : S=studio C=cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ss_acarico { get; set; } = null!;

    /// <summary>
    /// Campo libero (associato  a CAMPO1 nel memo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ss_campo1 { get; set; }

    /// <summary>
    /// Campo libero (associato  a CAMPO2 nel memo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ss_campo2 { get; set; }

    /// <summary>
    /// Campo libero (associato  a CAMPO3 nel memo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ss_campo3 { get; set; }

    /// <summary>
    /// Campo libero (associato  a CAMPO4 nel memo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ss_campo4 { get; set; }

    /// <summary>
    /// Campo libero (associato  a CAMPO5 nel memo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ss_campo5 { get; set; }

    /// <summary>
    /// Inviato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ss_inviato { get; set; } = null!;
}
