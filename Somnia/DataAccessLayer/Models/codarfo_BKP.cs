using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("caf_conto", "caf_codart", "codditt")]
[Table("codarfo_BKP")]
public partial class codarfo_BKP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int caf_conto { get; set; }

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string caf_codart { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? caf_codarfo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caf_desnote { get; set; }

    public short caf_rrfence { get; set; }

    public double caf_fcorrlt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? caf_ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? caf_opnome { get; set; }

    public double caf_percrip { get; set; }
}
