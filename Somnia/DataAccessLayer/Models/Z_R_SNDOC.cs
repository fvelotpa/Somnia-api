using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("sn_numdoc", "sn_anno", "sn_serie", "sn_tipork", "sn_riga", "sn_rigaD", "sn_codart", "sn_contatore", "codditt")]
[Table("Z_R_SNDOC")]
public partial class Z_R_SNDOC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sn_tipork { get; set; } = null!;

    [Key]
    public short sn_anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sn_serie { get; set; } = null!;

    [Key]
    public int sn_numdoc { get; set; }

    [Key]
    public int sn_riga { get; set; }

    [Key]
    public int sn_rigaD { get; set; }

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string sn_codart { get; set; } = null!;

    [Key]
    public int sn_contatore { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sn_matricola { get; set; }

    [Column(TypeName = "text")]
    public string? sn_note { get; set; }
}
