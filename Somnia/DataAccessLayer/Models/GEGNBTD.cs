using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "fdo_tipork", "fdo_anno", "fdo_serie", "fdo_numord", "codditt")]
[Table("GEGNBTD")]
public partial class GEGNBTD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string fdo_tipork { get; set; } = null!;

    [Key]
    public short fdo_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string fdo_serie { get; set; } = null!;

    [Key]
    public int fdo_numord { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string fdo_soloasa { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string fdo_tdflevas { get; set; } = null!;
}
