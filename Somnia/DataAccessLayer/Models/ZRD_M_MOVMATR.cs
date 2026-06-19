using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "anno", "serie", "numdoc", "riga", "damatricola", "amatricola")]
[Table("ZRD_M_MOVMATR")]
public partial class ZRD_M_MOVMATR
{
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string tipork { get; set; } = null!;

    [Key]
    public int anno { get; set; }

    [Key]
    [StringLength(1)]
    public string serie { get; set; } = null!;

    [Key]
    public int numdoc { get; set; }

    [Key]
    public int riga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string damatricola { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string amatricola { get; set; } = null!;

    public int? qta { get; set; }

    public int? inout { get; set; }

    public int? maga { get; set; }

    [Unicode(false)]
    public string? note { get; set; }
}
