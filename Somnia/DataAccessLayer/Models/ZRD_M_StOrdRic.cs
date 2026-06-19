using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "anno", "serie", "numord")]
[Table("ZRD_M_StOrdRic")]
public partial class ZRD_M_StOrdRic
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
    public short anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string serie { get; set; } = null!;

    [Key]
    public int numord { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Stampato { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Stato { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataStampa { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataEsecuzione { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Operatore { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UltAgg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FlRist { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCons { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Note { get; set; }
}
