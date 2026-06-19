using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_GRID_UTE")]
public partial class Z_R_GRID_UTE
{
    [StringLength(20)]
    [Unicode(false)]
    public string Utente { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ngrid { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string ncampo { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? titolo { get; set; }

    public int? pos { get; set; }

    public int? larg { get; set; }

    [StringLength(1)]
    public string Visibile { get; set; } = null!;

    public int? colore { get; set; }
}
