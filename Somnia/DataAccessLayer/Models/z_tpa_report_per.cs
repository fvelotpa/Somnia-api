using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class z_tpa_report_per
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    public int? cod_report { get; set; }

    public int? stato { get; set; }

    public int? pers1 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? parametri { get; set; }
}
