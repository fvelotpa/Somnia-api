using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_02_fabbisogni_ris01")]
public partial class z_tpa_02_fabbisogni_ris01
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

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? fabbisogni { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr { get; set; }

    public double? cod_forn_pref { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? alias { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? impcli { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? implav { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? ordacq { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? ordlav { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? promrp { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? giacenza { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? differenza { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? disponibilita { get; set; }

    public double? giac_mag1 { get; set; }

    public double? imp_mag1 { get; set; }

    public double? prep_mag1 { get; set; }
}
