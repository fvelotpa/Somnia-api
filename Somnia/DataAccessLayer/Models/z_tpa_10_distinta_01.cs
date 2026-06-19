using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_10_distinta_01")]
public partial class z_tpa_10_distinta_01
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? padre { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descr { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descr_ingl { get; set; }

    public double? numero_riga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? figlio { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? um { get; set; }

    public double? quant { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_inizio { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_fine { get; set; }

    public double? prog { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? livello { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? spdato01 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? spdato02 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? spdato03 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? spdato04 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? spdato05 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? alias { get; set; }

    public double? cod_forn_pref { get; set; }

    public double? cod_forn_pref2 { get; set; }

    public double? giacenza_mag_a { get; set; }

    public double? giacenza_mag_b { get; set; }

    public double? giacenza_mag_c { get; set; }

    public double? preparato_mag_c { get; set; }

    public double? impcli { get; set; }

    public double? implav { get; set; }

    public double? ordacq { get; set; }

    public double? ordlav { get; set; }

    public double? promrp { get; set; }

    public double? disp { get; set; }

    public double? giacenza_mag_si_mrp { get; set; }

    public int? n_distinta { get; set; }

    public double? quant2 { get; set; }

    public double? disponibilita { get; set; }

    public double? costo_elementare_un { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? makebuy { get; set; }

    public double? costo_elementare_riga { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ver_costo_elementare { get; set; }

    public double? listino { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? sconti { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? flag_listino_speciale { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? valuta { get; set; }

    public double? costo_globale_riga { get; set; }

    public double? costo_globale_un { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ver_costo_globale { get; set; }

    public double? listino01 { get; set; }

    public double? listino02 { get; set; }

    public double? listino03 { get; set; }

    public double? listino04 { get; set; }

    [StringLength(1)]
    public string? proven { get; set; }
}
