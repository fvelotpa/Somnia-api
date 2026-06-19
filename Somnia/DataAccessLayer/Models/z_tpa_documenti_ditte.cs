using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_documenti_ditte")]
public partial class z_tpa_documenti_ditte
{
    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? area_doc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? codice_doc { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_doc { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? serie { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? nome_report_rpt { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_st { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? spe1 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? spe2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? spe3 { get; set; }
}
