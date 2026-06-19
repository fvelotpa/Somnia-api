using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "alv_codart", "alv_lotto", "alv_ncampo", "codditt")]
[Table("TTVALLOTTI")]
public partial class TTVALLOTTI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string alv_codart { get; set; } = null!;

    /// <summary>
    /// id.num. lotto
    /// </summary>
    [Key]
    public int alv_lotto { get; set; }

    /// <summary>
    /// n. campo
    /// </summary>
    [Key]
    public short alv_ncampo { get; set; }

    /// <summary>
    /// Valore numerico attribuito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal alv_valdouble { get; set; }

    /// <summary>
    /// valore data attribuito
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alv_valdata { get; set; }

    /// <summary>
    /// Valore stringa attribuito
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
    /// cod. param. qualità lotto
    /// </summary>
    public short alv_codpqua { get; set; }

    /// <summary>
    /// Descr. campo da campqua
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? alv_descamp { get; set; }

    /// <summary>
    /// Descr. del valore da compqua
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? alv_desval { get; set; }
}
