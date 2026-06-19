using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TI_CODIVA", "codditt")]
[Table("TRAPIVA")]
public partial class TRAPIVA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    public decimal TI_IMPONPR { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSPR { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSPEINDET { get; set; }
}
