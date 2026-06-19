using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "std_codcena", "std_codcfam", "std_commeca", "std_subcommeca", "std_mastro", "std_conto", "std_codart", "std_codlavo", "codditt")]
[Table("TTSTBUDGD")]
public partial class TTSTBUDGD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short std_codcena { get; set; }

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string std_codcfam { get; set; } = null!;

    [Key]
    public int std_commeca { get; set; }

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string std_subcommeca { get; set; } = null!;

    [Key]
    public int std_mastro { get; set; }

    [Key]
    public int std_conto { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string std_codart { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? std_desart { get; set; }

    [Key]
    public short std_codlavo { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? std_deslavo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? std_unmis { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal std_quantp { get; set; }

    [Column(TypeName = "money")]
    public decimal std_importop { get; set; }

    [Column(TypeName = "money")]
    public decimal std_impolistp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal std_quantc { get; set; }

    [Column(TypeName = "money")]
    public decimal std_importoc { get; set; }

    [Column(TypeName = "money")]
    public decimal std_impolistc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string std_origine { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string std_darave { get; set; } = null!;

    /// <summary>
    /// Note riga commessa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? std_note { get; set; }

    /// <summary>
    /// costo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal std_costoun { get; set; }

    /// <summary>
    /// prezzo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal std_przun { get; set; }
}
