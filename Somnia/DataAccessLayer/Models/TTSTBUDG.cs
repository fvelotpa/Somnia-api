using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "st_codcena", "st_codcfam", "st_commeca", "st_subcommeca", "st_mastro", "st_conto", "codditt")]
[Table("TTSTBUDG")]
public partial class TTSTBUDG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short st_codcena { get; set; }

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string st_codcfam { get; set; } = null!;

    [Key]
    public int st_commeca { get; set; }

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string st_subcommeca { get; set; } = null!;

    [Key]
    public int st_mastro { get; set; }

    [Key]
    public int st_conto { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? st_unmis { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_quantp { get; set; }

    [Column(TypeName = "money")]
    public decimal st_importop { get; set; }

    [Column(TypeName = "money")]
    public decimal st_impolistp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal st_quantc { get; set; }

    [Column(TypeName = "money")]
    public decimal st_importoc { get; set; }

    [Column(TypeName = "money")]
    public decimal st_impolistc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string st_origine { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string st_darave { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? st_desconto { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? st_desmastro { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? st_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? st_descfam { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? st_descomme { get; set; }

    /// <summary>
    /// Note riga commessa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? st_note { get; set; }

    /// <summary>
    /// costo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal st_costoun { get; set; }

    /// <summary>
    /// prezzo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal st_przun { get; set; }
}
