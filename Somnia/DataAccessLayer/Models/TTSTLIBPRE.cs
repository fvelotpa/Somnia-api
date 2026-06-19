using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "lp_codcope", "lp_tipore", "codditt")]
[Table("TTSTLIBPRE")]
public partial class TTSTLIBPRE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short lp_codcope { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string lp_tipore { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g13 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g14 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g15 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g16 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g17 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g18 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g19 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g20 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g21 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g22 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g23 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g24 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g25 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g26 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g27 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g28 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g29 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g30 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_g31 { get; set; }
}
