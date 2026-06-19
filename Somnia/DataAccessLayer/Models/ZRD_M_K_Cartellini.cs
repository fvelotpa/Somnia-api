using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "CodID", "codart", "Tipo")]
[Table("ZRD_M_K_Cartellini")]
public partial class ZRD_M_K_Cartellini
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int CodID { get; set; }

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [Key]
    public int Tipo { get; set; }

    public int? NumCart { get; set; }

    public int? TotCart { get; set; }

    public double? Qta { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Contenitore { get; set; }

    public double? QtaPerCont { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string FL_scad { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DataInizio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFine { get; set; }

    [StringLength(13)]
    [Unicode(false)]
    public string? BarCode { get; set; }

    public int? CodFor { get; set; }
}
