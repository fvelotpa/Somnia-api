using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_descrizioni_varie")]
public partial class z_tpa_descrizioni_varie
{
    [StringLength(10)]
    [Unicode(false)]
    public string? codice_ditta { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? proc01 { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string proc02 { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string? cod01 { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? cod02 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? descrizione { get; set; }
}
