using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_DBimport")]
public partial class Z_R_DBimport
{
    [StringLength(255)]
    public string? Padre { get; set; }

    [StringLength(255)]
    public string? Componente { get; set; }

    public double? Qta { get; set; }

    public double? Posizione { get; set; }
}
