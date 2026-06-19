using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori di ciascuna valutazione
/// </summary>
[PrimaryKey("vau_conto", "vau_datval", "vau_codcatq", "vau_codattr", "codditt")]
[Table("valvalu")]
public partial class valvalu
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. fornitore
    /// </summary>
    [Key]
    public int vau_conto { get; set; }

    /// <summary>
    /// data valutazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime vau_datval { get; set; }

    /// <summary>
    /// cod categoria di valutazione
    /// </summary>
    [Key]
    public short vau_codcatq { get; set; }

    /// <summary>
    /// Cod. attributo di valutazione
    /// </summary>
    [Key]
    public short vau_codattr { get; set; }

    /// <summary>
    /// valore riscontrato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vau_valore { get; set; }

    /// <summary>
    /// punteggio attribuito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vau_punti { get; set; }
}
