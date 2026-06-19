using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_liv1", "tt_liv2", "tt_liv3", "codditt")]
[Table("TTSTVEN")]
public partial class TTSTVEN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_liv1 { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_liv2 { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_liv3 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_desliv1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_desliv2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_desliv3 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tt_unmis { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_val2 { get; set; }

    /// <summary>
    /// costo venduto 1 (per margini di contrib)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_cosvend1 { get; set; }

    /// <summary>
    /// costo venduto 2 (per margini di contrib)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_cosvend2 { get; set; }
}
