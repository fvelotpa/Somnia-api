using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDT", "codart")]
[Table("ZRD_P_FileImp")]
public partial class ZRD_P_FileImp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDT { get; set; }

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [StringLength(120)]
    [Unicode(false)]
    public string? descr { get; set; }

    public int? DaMag { get; set; }

    public int? AMag { get; set; }

    public double? Qta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Fl { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? Ubicazione { get; set; }
}
