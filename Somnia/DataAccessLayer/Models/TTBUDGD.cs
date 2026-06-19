using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bud_riga", "bud_rigaa", "codditt")]
[Table("TTBUDGD")]
public partial class TTBUDGD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_riga { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_rigaa { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bud_codart { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? bud_desart { get; set; }

    public short? bud_codlavo { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? bud_deslavo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? bud_unmis { get; set; }

    [Column(TypeName = "money")]
    public decimal bud_valannini { get; set; }

    [Column(TypeName = "money")]
    public decimal bud_vallistini { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_qtaannini { get; set; }

    [Column(TypeName = "money")]
    public decimal bud_valannrev { get; set; }

    [Column(TypeName = "money")]
    public decimal bud_vallistrev { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_qtaannrev { get; set; }

    [Column(TypeName = "money")]
    public decimal bud_valanncon { get; set; }

    [Column(TypeName = "money")]
    public decimal bud_vallistcon { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_qtaanncon { get; set; }
}
