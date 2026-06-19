using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_PERM_UTENTE")]
public partial class Z_R_PERM_UTENTE
{
    public string utente { get; set; } = null!;

    public string codditt { get; set; } = null!;

    public int? id_menu { get; set; }

    [StringLength(1)]
    public string? permessi { get; set; }

    [StringLength(1)]
    public string? DBCENT { get; set; }
}
