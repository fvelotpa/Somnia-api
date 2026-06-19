using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori di valutazione
/// </summary>
[PrimaryKey("vav_codcatq", "vav_codattr", "vav_min", "vav_max", "codditt")]
[Table("valoval")]
public partial class valoval
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod categoria di valutazione
    /// </summary>
    [Key]
    public short vav_codcatq { get; set; }

    /// <summary>
    /// Cod. attributo di valutazione
    /// </summary>
    [Key]
    public short vav_codattr { get; set; }

    /// <summary>
    /// valore minimo (da)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vav_min { get; set; }

    /// <summary>
    /// valore massimo (a)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vav_max { get; set; }

    /// <summary>
    /// punteggio attribuito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vav_punti { get; set; }

    [ForeignKey("vav_codcatq, vav_codattr, codditt")]
    [InverseProperty("valovals")]
    public virtual attrval attrval { get; set; } = null!;
}
