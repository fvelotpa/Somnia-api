using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bu_riga", "codditt")]
[Table("TTBUDG")]
public partial class TTBUDG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_riga { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string bu_subcommeca { get; set; } = null!;

    public int bu_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? bu_origine { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string bu_darave { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? bu_unmis { get; set; }

    [Column(TypeName = "money")]
    public decimal bu_valannini { get; set; }

    [Column(TypeName = "money")]
    public decimal bu_vallistini { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtaannini { get; set; }

    [Column(TypeName = "money")]
    public decimal bu_valannrev { get; set; }

    [Column(TypeName = "money")]
    public decimal bu_vallistrev { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtaannrev { get; set; }

    [Column(TypeName = "money")]
    public decimal bu_valanncon { get; set; }

    [Column(TypeName = "money")]
    public decimal bu_vallistcon { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtaanncon { get; set; }

    /// <summary>
    /// Da ribaltare (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_ribalt { get; set; } = null!;

    /// <summary>
    /// Solo ribaltamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_solorib { get; set; } = null!;

    /// <summary>
    /// Note riga commessa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bu_note { get; set; }

    /// <summary>
    /// costo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal bu_costoun { get; set; }

    /// <summary>
    /// prezzo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal bu_przun { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? bu_desconto { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? bu_dessubc { get; set; }
}
