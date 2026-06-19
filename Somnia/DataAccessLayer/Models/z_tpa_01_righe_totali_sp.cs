using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_01_righe_totali_sp")]
public partial class z_tpa_01_righe_totali_sp
{
    public long posizione { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string nome_societa { get; set; } = null!;

    public double? sequenza_riga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string codice { get; set; } = null!;

    public double? quant { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_cons_conf { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? stato_riga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_cons_conf_str { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tipo { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? serie { get; set; }

    public double? anno { get; set; }

    public double? numero_ord { get; set; }

    public double? cod_cli_for { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_doc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? procedura { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? rif1 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? rif2 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? rif3 { get; set; }

    public double? prog { get; set; }

    public double? magaz1 { get; set; }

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

    public double? impcli { get; set; }

    public double? implav { get; set; }

    public double? ordacq { get; set; }

    public double? ordlav { get; set; }

    public double? promrp { get; set; }

    public double? disponibilita { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr_forn_pref { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? ar_inesaur { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? ar_critico { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? ar_blocco { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? numero_ordine { get; set; }
}
