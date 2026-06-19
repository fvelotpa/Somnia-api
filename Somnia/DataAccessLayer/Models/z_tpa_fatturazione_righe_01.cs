using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_fatturazione_righe_01")]
public partial class z_tpa_fatturazione_righe_01
{
    [StringLength(40)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    public int? num_prot { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? data_prot { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? num_doc { get; set; }

    public int? num_riga { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? codice { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    public double? qta_fat { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? valuta { get; set; }

    public double? pr_lordo { get; set; }

    public double? pr_netto { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_cli_diap { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? cod_cli { get; set; }

    [StringLength(101)]
    [Unicode(false)]
    public string? rag_soc_cli { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um { get; set; }

    public double? imp_netto_riga { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? div_com { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? desc_div_com { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? art_omaggio { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipo_doc { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? mese_fat { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? anno_fat { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? sconti_riga { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_age01 { get; set; }

    public double? imp_age01 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_age02 { get; set; }

    public double? imp_age02 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_age03 { get; set; }

    public double? imp_age03 { get; set; }

    public int? campo1 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? id_serie { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? id_doc { get; set; }

    public int? campo2 { get; set; }
}
