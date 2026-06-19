using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_M_Budget_backup")]
public partial class ZRD_M_Budget_backup
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int conto { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    public int anno { get; set; }

    public int? QTA { get; set; }

    public double? Valore { get; set; }

    public int? QTA_2 { get; set; }

    public double? Valore_2 { get; set; }
}
