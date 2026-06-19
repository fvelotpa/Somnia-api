using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_02_giacenza_ragg")]
public partial class z_tpa_02_giacenza_ragg
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? quant { get; set; }
}
