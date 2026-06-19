using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bi_sezbil", "bi_riga", "codditt")]
[Table("TBILANC")]
public partial class TBILANC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bi_sezbil { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bi_riga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_gruppo1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_mastro1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_sotcon1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bi_descr1 { get; set; }

    [Column(TypeName = "money")]
    public decimal? bi_saldo1 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? bi_tipo1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_gruppo2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_mastro2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_sotcon2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bi_descr2 { get; set; }

    [Column(TypeName = "money")]
    public decimal? bi_saldo2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? bi_tipo2 { get; set; }

    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string bi_codpcon { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_codmast1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bi_codmast2 { get; set; }
}
