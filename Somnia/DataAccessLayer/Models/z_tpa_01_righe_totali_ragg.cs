using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_01_righe_totali_ragg")]
public partial class z_tpa_01_righe_totali_ragg
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr2 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um { get; set; }

    public double? cod_forn_pref { get; set; }

    public double? cod_forn_pref2 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? alias { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr_forn_pref { get; set; }

    public double? impcli { get; set; }

    public double? implav { get; set; }

    public double? ordacq { get; set; }

    public double? ordlav { get; set; }

    public double? promrp { get; set; }

    public double? giacenza_si_mrp { get; set; }

    public double? disponibilita { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? blocco { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? vendibile { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? stato { get; set; }
}
