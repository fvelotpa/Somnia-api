using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TI_RK", "TI_CODIVA", "codditt")]
[Table("TRAPLIA")]
public partial class TRAPLIum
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
    public string TI_RK { get; set; } = null!;

    [Key]
    public short TI_CODIVA { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string TI_DESIVA { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal TI_ALIQ { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPONDED { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSDED { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPONIND { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSIND { get; set; }
}
