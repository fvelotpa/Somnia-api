using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "conto", "codart", "anno")]
[Table("ZRD_M_Budget")]
public partial class ZRD_M_Budget
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int conto { get; set; }

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [Key]
    public int anno { get; set; }

    public int? QTA { get; set; }

    public double? Valore { get; set; }

    public int? QTA_2 { get; set; }

    public double? Valore_2 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DesCli { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DesArt { get; set; }
}
