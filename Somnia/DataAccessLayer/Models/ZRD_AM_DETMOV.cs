using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "tipork", "serie", "numdoc", "anno", "rigaMOV", "riga")]
[Table("ZRD_AM_DETMOV")]
public partial class ZRD_AM_DETMOV
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string tipork { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string serie { get; set; } = null!;

    [Key]
    public int numdoc { get; set; }

    [Key]
    public int anno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime datdoc { get; set; }

    [Key]
    public int rigaMOV { get; set; }

    [Key]
    public int riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descart { get; set; }

    [StringLength(2)]
    public string? unmis { get; set; }

    public double? Qta { get; set; }

    public int? DaMag { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(1)]
    public string? garanzia { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_ult_agg { get; set; }
}
