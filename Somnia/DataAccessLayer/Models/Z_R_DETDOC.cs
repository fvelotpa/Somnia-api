using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("dt_numdoc", "dt_anno", "dt_serie", "dt_tipork", "dt_riga", "dt_rigaD", "codditt")]
[Table("Z_R_DETDOC")]
public partial class Z_R_DETDOC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string dt_tipork { get; set; } = null!;

    [Key]
    public short dt_anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string dt_serie { get; set; } = null!;

    [Key]
    public int dt_numdoc { get; set; }

    [Key]
    public int dt_riga { get; set; }

    [Key]
    public int dt_rigaD { get; set; }

    public short tm_tipobf_Sc { get; set; }

    public short dt_magaz { get; set; }

    public short dt_magaz2 { get; set; }

    public short dt_causale { get; set; }

    public short dt_causale2 { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string dt_codart { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string dt_unmis { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? dt_descr { get; set; }

    public double dt_colli { get; set; }

    public double dt_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal dt_prezzo { get; set; }

    public double dt_scont1 { get; set; }

    public double dt_scont2 { get; set; }

    public double dt_scont3 { get; set; }

    public double dt_scont4 { get; set; }

    public double dt_scont5 { get; set; }

    public double dt_scont6 { get; set; }

    public short dt_codiva { get; set; }

    [Column(TypeName = "money")]
    public decimal dt_preziva { get; set; }

    [Column(TypeName = "text")]
    public string? dt_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? dt_flsca { get; set; }
}
