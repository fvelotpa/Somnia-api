using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori campi speciali associati al task
/// </summary>
[PrimaryKey("alv_commeca", "alv_taskid", "alv_ncampo", "codditt")]
[Table("valtask")]
public partial class valtask
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// N. Commessa
    /// </summary>
    [Key]
    public int alv_commeca { get; set; }

    /// <summary>
    /// Num. progressivo task nella commessa
    /// </summary>
    [Key]
    public int alv_taskid { get; set; }

    /// <summary>
    /// n. campo
    /// </summary>
    [Key]
    public short alv_ncampo { get; set; }

    /// <summary>
    /// Valore attribuito al campo numerico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal alv_valdouble { get; set; }

    /// <summary>
    /// Valore attribuito al campo data
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alv_valdata { get; set; }

    /// <summary>
    /// Valore attribuito al campo stringa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? alv_valtext { get; set; }

    /// <summary>
    /// Valore attribuito al campo combo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_valcombo { get; set; } = null!;

    /// <summary>
    /// tipo campo (data, numero, combo, stringa)
    /// </summary>
    public short alv_tipcamp { get; set; }

    /// <summary>
    /// cod. tipo task (?)
    /// </summary>
    public short alv_codttas { get; set; }

    /// <summary>
    /// Descr. campo da camttas
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? alv_descamp { get; set; }

    /// <summary>
    /// Descr. del valore da comttas
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? alv_desval { get; set; }

    [ForeignKey("alv_commeca, alv_taskid, codditt")]
    [InverseProperty("valtasks")]
    public virtual task task { get; set; } = null!;
}
