using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_C_AnagCliFor")]
public partial class ZRD_C_AnagCliFor
{
    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    public int? conto { get; set; }

    public int? Color_1 { get; set; }

    public int? Color_2 { get; set; }

    public int? Color_3 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Note { get; set; }
}
