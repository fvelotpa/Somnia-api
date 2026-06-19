using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ti_percman", "codditt", "ti_tipork", "ti_codcesp", "ti_datreg", "ti_riga")]
[Table("TTCAMRDE")]
public partial class TTCAMRDE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// perc. manut. e rip (es. 5%)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ti_percman { get; set; }

    /// <summary>
    /// tipo record Acquisto / vendita
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ti_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. cespite
    /// </summary>
    [Key]
    public int ti_codcesp { get; set; }

    /// <summary>
    /// Data registrazione del movimento
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime ti_datreg { get; set; }

    /// <summary>
    /// Riga di movcesp
    /// </summary>
    [Key]
    public int ti_riga { get; set; }

    /// <summary>
    /// valore dell&apos;acquisto o della vendita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_valore { get; set; }

    /// <summary>
    /// numero giorni calcolato  dalla data del movimento fino a data  fine es.
    /// </summary>
    public short ti_giorni { get; set; }

    /// <summary>
    /// valore ponderato (= valore * giorni / 365)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ti_valpond { get; set; }
}
