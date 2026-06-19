using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "Anno", "se", "numord", "Riga", "codart", "codInv")]
[Table("ZRD_M_GestOrdInvNew")]
public partial class ZRD_M_GestOrdInvNew
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tipork { get; set; } = null!;

    [Key]
    public short Anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string se { get; set; } = null!;

    [Key]
    public int numord { get; set; }

    [Key]
    public int Riga { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codInv { get; set; } = null!;

    public bool? FL_Sel { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataSel { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? Qta { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataInvMail { get; set; }
}
