using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class z_tpa_stampa_ordine_acquisto_testatum
{
    [StringLength(40)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tipork { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? serie { get; set; }

    public double? anno { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? numero_ordine { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? fornitore { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? data_ordine { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? sta_ord { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? num_quot_gen { get; set; }

    public double? val_tot_doc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? dest_cod { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? dest_cod_ind { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? cod_int { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? valuta { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? resp { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tipo_ind { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? dest_rag { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? dest_via { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? dest_nazione { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dest_citta { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? dest_provincia { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? dest_cap { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? int_via { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? int_naz { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? int_citta { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? int_telefono { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? int_cap { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? int_provincia { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? int_fax { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? cod_mez_spe { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? cod_imb { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? cod_cond_pag { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? cod_resa_merce { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? valuta_cond { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? banca_app { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? cod_tipo_pag { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? cond_cond_pag_desc { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? des_tipo_pag { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? int_ragione { get; set; }

    [StringLength(17)]
    [Unicode(false)]
    public string? piva { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? desc_banca { get; set; }

    [StringLength(51)]
    [Unicode(false)]
    public string? desc_spe { get; set; }

    [StringLength(51)]
    [Unicode(false)]
    public string? desc_porto { get; set; }

    [StringLength(900)]
    [Unicode(false)]
    public string? annotazioni { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_documento { get; set; }

    public int? codice_tipo_bf { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_tipo_bf { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_causale_mov { get; set; }

    public int? numero_causale_mov { get; set; }

    [StringLength(2500)]
    [Unicode(false)]
    public string? annotazioni_coda { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ns_riferimenti { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? vs_riferimenti { get; set; }

    public double? plordo { get; set; }

    public double? pnetto { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_partenza { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ora_partenza { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_partenza_md { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ora_partenza_md { get; set; }

    public int? ncolli { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? int_naz_desc { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dest_nazione_desc { get; set; }

    [StringLength(80)]
    [Unicode(false)]
    public string? int_indirizzo_completo { get; set; }

    [StringLength(80)]
    [Unicode(false)]
    public string? dest_indirizzo_completo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? int_ragione2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dest_ragione2 { get; set; }

    public double? tm_impsca_1 { get; set; }

    public double? tm_impsca_2 { get; set; }

    public double? tm_impsca_3 { get; set; }

    public double? tm_impsca_4 { get; set; }

    public double? tm_impsca_5 { get; set; }

    public double? tm_impsca_6 { get; set; }

    public double? tm_impsca_7 { get; set; }

    public double? tm_impsca_8 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_1 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_3 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_4 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_5 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_6 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_7 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tm_datsca_8 { get; set; }

    public double? valore_tot_merce { get; set; }

    public double? tm_codiva_1 { get; set; }

    public double? tm_codiva_2 { get; set; }

    public double? tm_codiva_3 { get; set; }

    public double? tm_codiva_4 { get; set; }

    public double? tm_codiva_5 { get; set; }

    public double? tm_codiva_6 { get; set; }

    public double? tm_codiva_7 { get; set; }

    public double? tm_codiva_8 { get; set; }

    public double? tm_imponib_1 { get; set; }

    public double? tm_imponib_2 { get; set; }

    public double? tm_imponib_3 { get; set; }

    public double? tm_imponib_4 { get; set; }

    public double? tm_imponib_5 { get; set; }

    public double? tm_imponib_6 { get; set; }

    public double? tm_imponib_7 { get; set; }

    public double? tm_imponib_8 { get; set; }

    public double? tm_imposta_1 { get; set; }

    public double? tm_imposta_2 { get; set; }

    public double? tm_imposta_3 { get; set; }

    public double? tm_imposta_4 { get; set; }

    public double? tm_imposta_5 { get; set; }

    public double? tm_imposta_6 { get; set; }

    public double? tm_imposta_7 { get; set; }

    public double? tm_imposta_8 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_1 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_2 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_3 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_4 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_5 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_6 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_7 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_iva_8 { get; set; }

    public int? tm_codaspe { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? descr_aspetto { get; set; }

    public int? cod_vet { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr_vet { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? indir_vet { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? indir_esteso_vet { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? fax_vet { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tel_vet { get; set; }

    public double? netto_pagare { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_1 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_4 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_6 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_segno_s_a_7 { get; set; }

    public double? sconto_addebito_valore_un_s_a_1 { get; set; }

    public double? sconto_addebito_valore_un_s_a_2 { get; set; }

    public double? sconto_addebito_valore_un_s_a_3 { get; set; }

    public double? sconto_addebito_valore_un_s_a_4 { get; set; }

    public double? sconto_addebito_valore_un_s_a_5 { get; set; }

    public double? sconto_addebito_valore_un_s_a_6 { get; set; }

    public double? sconto_addebito_valore_un_s_a_7 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_1 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_4 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_6 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sconto_addebito_tipo_s_a_7 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_1 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_2 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_3 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_4 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_5 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_6 { get; set; }

    public double? sconto_addebito_valore_totale_s_a_7 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_1 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_2 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_3 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_4 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_5 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_6 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sconto_addebito_descrizione_s_a_7 { get; set; }

    public double? t_mag_vers { get; set; }

    public double? t_mag_imp { get; set; }

    [StringLength(2500)]
    [Unicode(false)]
    public string? annotazioni_odl { get; set; }

    [StringLength(10)]
    public string? CODAGE { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? AGENTE { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? EMAIL { get; set; }

    [StringLength(1)]
    public string? flg_email { get; set; }

    [StringLength(10)]
    public string? CODAGE2 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? AGENTE2 { get; set; }

    public double? CAPARRA { get; set; }
}
