using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codbanc", "codditt")]
[Table("TTSTBANC")]
public partial class TTSTBANC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short tt_codbanc { get; set; }

    /// <summary>
    /// cod. abi banca
    /// </summary>
    public int tt_abi { get; set; }

    /// <summary>
    /// cod. cab banca
    /// </summary>
    public int tt_cab { get; set; }

    /// <summary>
    /// Tipo risorsa (c.c., c/sbf, AI e AE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipris { get; set; } = null!;

    /// <summary>
    /// importo affidamento totale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_fido { get; set; }

    /// <summary>
    /// Desc. banca
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_desbanc { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_1 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_2 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_3 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_4 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_5 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_6 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_7 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_8 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_9 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_10 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_11 { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo_12 { get; set; }
}
