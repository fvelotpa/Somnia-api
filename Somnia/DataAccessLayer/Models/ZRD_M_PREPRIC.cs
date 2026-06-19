using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "anno", "serie", "numord", "riga", "codart")]
[Table("ZRD_M_PREPRIC")]
public partial class ZRD_M_PREPRIC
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
    public int anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string serie { get; set; } = null!;

    [Key]
    public int numord { get; set; }

    [Key]
    public int riga { get; set; }

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    public int? qtapre { get; set; }

    public bool? FL_pre { get; set; }
}
