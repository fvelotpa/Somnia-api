using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TI_TREGIVA", "TI_NREGIVA", "TI_CODIVA", "codditt")]
[Table("REGRIEP")]
public partial class REGRIEP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string TI_TREGIVA { get; set; } = null!;

    [Key]
    public short TI_NREGIVA { get; set; }

    [Key]
    public short TI_CODIVA { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string TI_DESIVA { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal TI_ALIQ { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPONPE { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSPE { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSPEINDET { get; set; }

    /// <summary>
    /// anno iva
    /// </summary>
    public short TI_ANNO { get; set; }
}
