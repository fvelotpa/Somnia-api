using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codmaga", "tt_codart", "codditt")]
[Table("TTPIPR")]
public partial class TTPIPR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short tt_codmaga { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_giaini { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_esist { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_evasi { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_daevad { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_impeg_12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_carp_12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_subbudg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_subimpeg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_subordp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_subcarp { get; set; }
}
