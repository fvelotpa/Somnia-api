using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_PerAzie")]
public partial class Z_R_PerAzie
{
    [StringLength(20)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    public short gruppo { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    [StringLength(1)]
    public string? fl_v { get; set; }

    [StringLength(1)]
    public string? fl_e { get; set; }
}
