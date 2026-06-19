using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("cs_codsgme", "codditt")]
[Table("coefsgr")]
public partial class coefsgr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. sottogruupo
    /// </summary>
    [Key]
    public short cs_codsgme { get; set; }

    /// <summary>
    /// coeff. gen.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_1 { get; set; }

    /// <summary>
    /// coeff. feb.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_2 { get; set; }

    /// <summary>
    /// coeff. mar.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_3 { get; set; }

    /// <summary>
    /// coeff. apr.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_4 { get; set; }

    /// <summary>
    /// coeff. mag.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_5 { get; set; }

    /// <summary>
    /// coeff. giu.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_6 { get; set; }

    /// <summary>
    /// coeff. lug.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_7 { get; set; }

    /// <summary>
    /// coeff. ago.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_8 { get; set; }

    /// <summary>
    /// coeff. set.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_9 { get; set; }

    /// <summary>
    /// coeff. ott.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_10 { get; set; }

    /// <summary>
    /// coeff. nov.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_11 { get; set; }

    /// <summary>
    /// coeff. dic.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_coef_12 { get; set; }
}
