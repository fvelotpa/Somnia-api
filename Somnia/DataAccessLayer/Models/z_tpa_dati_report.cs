using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_dati_report")]
public partial class z_tpa_dati_report
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    public int? opz1 { get; set; }

    public int? opz2 { get; set; }

    public int? opz3 { get; set; }

    public int? opz4 { get; set; }

    public int? opz5 { get; set; }

    public double? dato1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dato2 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dato3 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dato4 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dato5 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? data_ins { get; set; }
}
