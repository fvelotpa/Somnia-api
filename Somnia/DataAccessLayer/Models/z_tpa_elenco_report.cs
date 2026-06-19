using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_elenco_report")]
public partial class z_tpa_elenco_report
{
    public double? cod_report { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? desc_report { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? nome_report_rpt { get; set; }

    public int? opt1 { get; set; }

    public int? opt2 { get; set; }

    public int? opt3 { get; set; }

    public int? opt4 { get; set; }

    public int? opt5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? area { get; set; }

    public int? testa_righe { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_mnu { get; set; }
}
