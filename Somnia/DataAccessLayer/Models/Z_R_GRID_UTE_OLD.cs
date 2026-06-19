using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_GRID_UTE_OLD")]
public partial class Z_R_GRID_UTE_OLD
{
    [StringLength(20)]
    [Unicode(false)]
    public string? Utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ngrid { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ncampo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? titolo { get; set; }

    public int? pos { get; set; }

    public int? larg { get; set; }
}
