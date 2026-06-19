using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRT_GRID_UTE")]
public partial class ZRT_GRID_UTE
{
    [StringLength(20)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [StringLength(50)]
    public string ngrid { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? ncampo { get; set; }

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

    [StringLength(1)]
    public string? ABILITATO { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? TipoColonna { get; set; }
}
