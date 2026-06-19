using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_Tab_TipoRk")]
public partial class Z_R_Tab_TipoRk
{
    [StringLength(1)]
    public string tipo_rk { get; set; } = null!;

    public string? Descrizione { get; set; }

    public int? VCarSca { get; set; }
}
