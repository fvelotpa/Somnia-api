using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_GRID_OLD")]
public partial class Z_R_GRID_OLD
{
    public string ngrid { get; set; } = null!;

    [StringLength(20)]
    public string ncampo { get; set; } = null!;

    [StringLength(50)]
    public string? titolo { get; set; }

    public int? pos { get; set; }

    public int? larg { get; set; }

    public int? Classe { get; set; }

    public int? colore { get; set; }

    public string? visualizza { get; set; }
}
