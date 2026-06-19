using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ncd_anno", "ncd_progr", "ncd_codtdif", "codditt")]
[Table("TTRAPPDIF")]
public partial class TTRAPPDIF
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Anno rapporto NC
    /// </summary>
    [Key]
    public short ncd_anno { get; set; }

    /// <summary>
    /// N. id. rapporto NC
    /// </summary>
    [Key]
    public int ncd_progr { get; set; }

    /// <summary>
    /// Cod. tipo difetto
    /// </summary>
    [Key]
    public short ncd_codtdif { get; set; }

    /// <summary>
    /// quantità che presenta il difetto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ncd_quant { get; set; }
}
