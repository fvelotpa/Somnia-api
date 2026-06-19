using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "pb_riga", "codditt")]
[Table("TTPBUDG")]
public partial class TTPBUDG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pb_riga { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string pb_subcommeca { get; set; } = null!;

    public int pb_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? pb_origine { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pb_darave { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? pb_unmis { get; set; }

    /// <summary>
    /// Da ribaltare (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_ribalt { get; set; } = null!;

    /// <summary>
    /// Solo ribaltamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pb_solorib { get; set; } = null!;
}
