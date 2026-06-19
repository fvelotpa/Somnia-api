using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "cs_codfigli", "codditt")]
[Table("TTCOMPSPE")]
public partial class TTCOMPSPE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. articolo del componente da agg. a quelli delle d.b.
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cs_codfigli { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal cs_quant { get; set; }
}
