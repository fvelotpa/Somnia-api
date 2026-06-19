using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_stampa_documenti_01")]
public partial class z_tpa_stampa_documenti_01
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_conto { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? t_tipo_doc { get; set; }

    public int? t_anno { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? t_serie { get; set; }

    public int? t_numero_ordine { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? t_data_ordine { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? t_riferimento { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_tipo_bf { get; set; }

    public double? t_cod_pagamento { get; set; }

    public double? t_magaz1 { get; set; }

    public double? t_magaz2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? t_porto { get; set; }

    public double? t_cod_dest1 { get; set; }

    public double? t_cod_dest2 { get; set; }

    public double? t_cod_ese { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_mag_imp { get; set; }

    public double? r_numero_riga { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? r_codice_articolo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? r_data_consegna { get; set; }

    public double? r_magaz1 { get; set; }

    public double? r_magaz2 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? r_um { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? r_descrizione_articolo { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? r_colli { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? r_colli_eva { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? r_quant { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? r_quant_eva { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? r_flag_evas { get; set; }

    public double? r_cod_iva { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? t_an_descr1 { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? t_an_descr2 { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? t_an_indir { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? t_an_cap { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? t_an_citta { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? t_an_prov { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_an_cod_stato { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? t_dd_nomdest { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? t_dd_indest { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? t_dd_capdest { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? t_dd_locdest { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_dd_cod_stato { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? t_dd_prodest { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? id_doc { get; set; }

    public double? r_prezzo_un { get; set; }

    public double? r_sconto1 { get; set; }

    public double? r_sconto2 { get; set; }

    public double? r_sconto3 { get; set; }

    public double? r_sconto4 { get; set; }

    public double? r_sconto5 { get; set; }

    public double? r_sconto6 { get; set; }

    public double? r_prezzo_netto_riga { get; set; }

    public int? cod_caus_mag { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? r_data_consegna_numero { get; set; }

    public double? r_prezzo_netto_riga_totale { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? flag_omaggio { get; set; }

    public int? cod_valuta { get; set; }

    public int? registro { get; set; }

    public double? giac_mag_a { get; set; }

    public double? giac_mag_b { get; set; }

    public double? giac_mag_c { get; set; }

    public double? giac_mag_d { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? alias { get; set; }
}
