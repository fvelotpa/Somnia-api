using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "anno", "serie", "numdoc", "riga", "Matricola", "damatricola", "amatricola")]
[Table("ZRD_M_MATRMOV")]
public partial class ZRD_M_MATRMOV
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

    [Column(TypeName = "datetime")]
    public DateTime? data { get; set; }

    [Key]
    public int riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string Matricola { get; set; } = null!;

    [Key]
    public int damatricola { get; set; }

    [Key]
    public int amatricola { get; set; }

    [Unicode(false)]
    public string? note { get; set; }
}
