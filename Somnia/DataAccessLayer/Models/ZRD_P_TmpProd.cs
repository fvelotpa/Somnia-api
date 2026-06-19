using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "tipork", "anno", "se", "NumOrd", "Riga", "CodArt")]
[Table("ZRD_P_TmpProd")]
public partial class ZRD_P_TmpProd
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tipork { get; set; } = null!;

    [Key]
    public short anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string se { get; set; } = null!;

    [Key]
    public int NumOrd { get; set; }

    [Key]
    public int Riga { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string CodArt { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DataProdIni { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataProdFin { get; set; }

    public int? NumOp { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? IDFoglio { get; set; }

    public float? Ore { get; set; }

    public int? QtaProd { get; set; }
}
