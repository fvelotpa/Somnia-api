using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_GRID_bkp")]
public partial class Z_R_GRID_bkp
{
    [StringLength(50)]
    public string ngrid { get; set; } = null!;

    [StringLength(20)]
    public string ncampo { get; set; } = null!;

    [StringLength(50)]
    public string? titolo { get; set; }

    public int? pos { get; set; }

    public int? larg { get; set; }

    public int? Classe { get; set; }

    public int? colore { get; set; }

    [StringLength(1)]
    public string visualizza { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? Format { get; set; }
}
