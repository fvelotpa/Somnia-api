using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_stampa_ordine_acquisto_righe")]
public partial class z_tpa_stampa_ordine_acquisto_righe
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

    [StringLength(15)]
    [Unicode(false)]
    public string? numero_ordine { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? numero_riga { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? articolo { get; set; }

    [StringLength(80)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? alias { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? data_cons { get; set; }

    [Column(TypeName = "numeric(5, 0)")]
    public decimal? numero_cons { get; set; }

    public double? prezzo_netto_un { get; set; }

    public double? qtotale { get; set; }

    public double? qevaso { get; set; }

    public double? qresiduo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? stato_cons { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? num_quot { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_fornitore { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? cod_art_for { get; set; }

    public double? importo_riga { get; set; }

    [StringLength(2500)]
    [Unicode(false)]
    public string? annotazioni { get; set; }

    public double? qta_db { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um_db { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? sconti_riga { get; set; }

    [StringLength(950)]
    [Unicode(false)]
    public string? annotazioni2 { get; set; }

    [StringLength(950)]
    [Unicode(false)]
    public string? annotazioni3 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione2 { get; set; }

    [StringLength(950)]
    [Unicode(false)]
    public string? annotazioni1 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_cons_form { get; set; }

    public double? iva { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? annotazioni_ddt { get; set; }

    public double? r_giac_mag_1 { get; set; }

    public double? r_giac_mag_pr { get; set; }

    public double? r_pre_mag_1 { get; set; }

    public double? r_pre_mag_pr { get; set; }

    public double? r_disp_mag_pr { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? annotazioni_odl_riga { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? annotazioni4 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? annotazioni5 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? rif_estremi_doc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? da_controllare { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? controllato { get; set; }

    public double? PROVAGE { get; set; }

    public double? PROVAGE2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? stasino { get; set; }
}
