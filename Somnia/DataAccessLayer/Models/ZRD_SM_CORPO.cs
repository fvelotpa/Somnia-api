using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDC", "IDT")]
[Table("ZRD_SM_CORPO")]
public partial class ZRD_SM_CORPO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDC { get; set; }

    [Key]
    public int IDT { get; set; }

    public int Riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CodArt { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? DescArt { get; set; }

    public double Qta { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataSca { get; set; }

    public int? MagProd { get; set; }

    public int? MagImp { get; set; }
}
