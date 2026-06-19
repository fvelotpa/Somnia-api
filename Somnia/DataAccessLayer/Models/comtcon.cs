using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Range e valori combo per tipo controllo (Q)
/// </summary>
[PrimaryKey("vt_codtcon", "vt_ncampo", "vt_item", "codditt")]
[Table("comtcon")]
public partial class comtcon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabella tipo controllo
    /// </summary>
    [Key]
    public short vt_codtcon { get; set; }

    /// <summary>
    /// Indice del combo
    /// </summary>
    [Key]
    public short vt_ncampo { get; set; }

    /// <summary>
    /// indice del valore possibile
    /// </summary>
    [Key]
    public short vt_item { get; set; }

    /// <summary>
    /// Valore da memorizzare (per i combo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vt_valore { get; set; } = null!;

    /// <summary>
    /// Descr. del valore (per i combo)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string vt_desval { get; set; } = null!;

    /// <summary>
    /// Valore double 1 (per i double)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vt_quant1 { get; set; }

    /// <summary>
    /// Valore double 2 (per i double)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vt_quant2 { get; set; }

    /// <summary>
    /// Risultato qualità : C=conforme N=non conforme R=in deroga
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vt_result { get; set; } = null!;

    [ForeignKey("vt_codtcon, vt_ncampo, codditt")]
    [InverseProperty("comtcons")]
    public virtual camtcon camtcon { get; set; } = null!;
}
