using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori collaudi
/// </summary>
[PrimaryKey("alv_annocoll", "alv_progrcoll", "alv_sottolotto", "alv_ncampo", "codditt")]
[Table("valcoll")]
public partial class valcoll
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// anno collaudo
    /// </summary>
    [Key]
    public short alv_annocoll { get; set; }

    /// <summary>
    /// progr. collaudo
    /// </summary>
    [Key]
    public int alv_progrcoll { get; set; }

    /// <summary>
    /// n. campo
    /// </summary>
    [Key]
    public short alv_ncampo { get; set; }

    /// <summary>
    /// valore numerico attribuito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal alv_valdouble { get; set; }

    /// <summary>
    /// valore data attribuito
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alv_valdata { get; set; }

    /// <summary>
    /// Valore stringa a ttribuito
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? alv_valtext { get; set; }

    /// <summary>
    /// Valore combobox attribuito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_valcombo { get; set; } = null!;

    /// <summary>
    /// tipo campo
    /// </summary>
    public short alv_tipcamp { get; set; }

    /// <summary>
    /// Risultato (C=conforme N=non conf. R=con riserva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string alv_result { get; set; } = null!;

    /// <summary>
    /// Cod. tipo controllo
    /// </summary>
    public short alv_codtcon { get; set; }

    /// <summary>
    /// descr. valore combo da comtcol
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? alv_desval { get; set; }

    /// <summary>
    /// desc. campo da camtcol
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? alv_descamp { get; set; }

    /// <summary>
    /// id. sotto-lotto
    /// </summary>
    [Key]
    public int alv_sottolotto { get; set; }

    [ForeignKey("alv_annocoll, alv_progrcoll, alv_sottolotto, codditt")]
    [InverseProperty("valcolls")]
    public virtual collsotl collsotl { get; set; } = null!;
}
