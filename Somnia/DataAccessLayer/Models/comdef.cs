using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("cd_escomp", "cd_conto", "cd_codcena", "cd_codcfam", "cd_commeca", "cd_subcommeca", "cd_origine", "codditt")]
[Table("comdef")]
public partial class comdef
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short cd_escomp { get; set; }

    [Key]
    public int cd_conto { get; set; }

    [Key]
    public short cd_codcena { get; set; }

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cd_codcfam { get; set; } = null!;

    [Key]
    public int cd_commeca { get; set; }

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string cd_subcommeca { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cd_origine { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string cd_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quant { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? cd_darave { get; set; }

    [Column(TypeName = "money")]
    public decimal cd_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal cd_impolist { get; set; }

    [Column(TypeName = "money")]
    public decimal cd_importoda { get; set; }

    [Column(TypeName = "money")]
    public decimal cd_impolistda { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? cd_datagg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal cd_quantda { get; set; }
}
