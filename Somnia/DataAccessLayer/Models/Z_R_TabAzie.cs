using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_TabAzie")]
public partial class Z_R_TabAzie
{
    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    public int? Colore { get; set; }
}
