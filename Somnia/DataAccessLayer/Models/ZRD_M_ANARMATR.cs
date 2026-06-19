using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "codart", "matricola")]
[Table("ZRD_M_ANARMATR")]
public partial class ZRD_M_ANARMATR
{
    [Key]
    [StringLength(12)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string matricola { get; set; } = null!;

    public int? tipomatr { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descrart { get; set; }

    [StringLength(1)]
    public string? stato { get; set; }

    [StringLength(1)]
    public string? tipocr { get; set; }

    [Unicode(false)]
    public string? note { get; set; }

    public int? ID_MOV { get; set; }
}
