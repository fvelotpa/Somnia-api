using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Riepilogo codici iva per chiusura
/// </summary>
[PrimaryKey("codditt", "ci_progr", "ci_codiva")]
[Table("rechiusciva")]
public partial class rechiusciva
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int ci_progr { get; set; }

    /// <summary>
    /// Codice iva
    /// </summary>
    [Key]
    public int ci_codiva { get; set; }

    /// <summary>
    /// Valore documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ci_impdoc { get; set; }

    /// <summary>
    /// Incassato documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ci_ivadoc { get; set; }

    /// <summary>
    /// Totale documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ci_totdoc { get; set; }

    /// <summary>
    /// Non incassato documenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ci_impsco { get; set; }

    /// <summary>
    /// Valore scontrini stampati
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ci_ivasco { get; set; }

    /// <summary>
    /// Totale scontrini
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ci_totsco { get; set; }
}
