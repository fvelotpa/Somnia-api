using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati per Legge Tremonti bis
/// </summary>
[PrimaryKey("codditt", "tr_escomp")]
[Table("tremont")]
public partial class tremont
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. esercizio (tabesco)
    /// </summary>
    [Key]
    public short tr_escomp { get; set; }

    /// <summary>
    /// Importo acquisti beni strum nell&apos;eserc. (per ogni anno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_acquisti { get; set; }

    /// <summary>
    /// Importo cessionii beni strum nell&apos;eserc. (per ogni anno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_vendite { get; set; }

    /// <summary>
    /// Importo investimenti netti (diff. dei due campi sopra) (per ogni anno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_invnetti { get; set; }

    /// <summary>
    /// Importo inv. dell&apos;esercizio escluso dei 5 eserc. base (per i soli anni del calcolo agevolaz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_impescl { get; set; }

    /// <summary>
    /// Importo degli inv dei 4 anni/eserc  (per i soli anni del calcolo agevolaz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_tot4anni { get; set; }

    /// <summary>
    /// Importo  degli inv medi annui dei 4 anni/eserc.  (per i soli anni del calcolo agevolaz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_mediainv { get; set; }

    /// <summary>
    /// Importo eccedenza dell&apos;es. sulla media  (per i soli anni del calcolo agevolaz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_eccanno { get; set; }

    /// <summary>
    /// Importo  del reddito detassato  (per i soli anni del calcolo agevolaz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tr_reddetas { get; set; }
}
