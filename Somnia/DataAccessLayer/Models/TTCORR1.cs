using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_giorno", "codditt")]
[Table("TTCORR1")]
public partial class TTCORR1
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// giorno
    /// </summary>
    [Key]
    public short tt_giorno { get; set; }

    /// <summary>
    /// descr. giono (es. lun, mar, ecc)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tt_desday { get; set; }

    /// <summary>
    /// importo totale lordo del giorno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imptotl { get; set; }

    /// <summary>
    /// Imponibile 1.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impon1 { get; set; }

    /// <summary>
    /// Iva 1.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_iva1 { get; set; }

    /// <summary>
    /// Imponibile 2.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impon2 { get; set; }

    /// <summary>
    /// Iva 2.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_iva2 { get; set; }

    /// <summary>
    /// Imponibile 3.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impon3 { get; set; }

    /// <summary>
    /// Iva 3.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_iva3 { get; set; }

    /// <summary>
    /// Imponibile 4.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impon4 { get; set; }

    /// <summary>
    /// Iva 4.a aliquota iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_iva4 { get; set; }
}
