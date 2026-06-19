using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Totali chiusure per documento
/// </summary>
[PrimaryKey("codditt", "cd_progr", "cd_tipork")]
[Table("rechiuscdoc")]
public partial class rechiuscdoc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int cd_progr { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cd_tipork { get; set; } = null!;

    /// <summary>
    /// Numero totale dei documenti
    /// </summary>
    public int cd_totdoc { get; set; }

    /// <summary>
    /// Valore documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_valdoc { get; set; }

    /// <summary>
    /// Incassato documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_incdoc { get; set; }

    /// <summary>
    /// Non incassato documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_noincdoc { get; set; }

    /// <summary>
    /// Valore scontrini stampati
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_valsco { get; set; }

    /// <summary>
    /// Incassato scontrini
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_incsco { get; set; }

    /// <summary>
    /// Non incassato scontrini
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_noincsco { get; set; }
}
