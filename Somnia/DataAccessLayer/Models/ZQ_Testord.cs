using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_Testord")]
public partial class ZQ_Testord
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int td_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_tipork { get; set; } = null!;

    public short td_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_serie { get; set; } = null!;

    public int td_numord { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime td_datord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? td_riferim { get; set; }

    public short td_tipobf { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? td_datcons { get; set; }

    public short td_codpaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? td_datapag { get; set; }

    public short td_codagen { get; set; }

    public short td_listino { get; set; }

    public short td_controp { get; set; }

    public double td_scont1 { get; set; }

    public double td_scont2 { get; set; }

    public double td_scopag { get; set; }

    public short td_magaz { get; set; }

    public short td_magaz2 { get; set; }

    [Column(TypeName = "money")]
    public decimal td_bolli { get; set; }

    [Column(TypeName = "money")]
    public decimal td_speinc { get; set; }

    [Column(TypeName = "money")]
    public decimal td_speacc { get; set; }

    [Column(TypeName = "money")]
    public decimal td_speaccv { get; set; }

    public short td_valuta { get; set; }

    public double td_cambio { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_scorpo { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_acuradi { get; set; } = null!;

    public short td_vettor { get; set; }

    public int td_totcoll { get; set; }

    public short td_caustra { get; set; }

    [Column(TypeName = "text")]
    public string? td_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_flevas { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_flstam { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? td_porto { get; set; }

    public int td_coddest { get; set; }

    public int td_coddest2 { get; set; }

    public short td_codese { get; set; }

    public short td_codagen2 { get; set; }

    public double td_peso { get; set; }

    public double td_pesonetto { get; set; }

    public short td_codaspe { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? td_aspetto { get; set; }

    public short td_annpar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_alfpar { get; set; } = null!;

    public int td_numpar { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? td_datpar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_flspinc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_flboll { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal td_impprov { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totprov { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totprov2 { get; set; }

    [Column(TypeName = "money")]
    public decimal td_pagato { get; set; }

    [Column(TypeName = "money")]
    public decimal td_abbuono { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totomag { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totdoc { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totdocv { get; set; }

    [Column(TypeName = "money")]
    public decimal? td_totmerce { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totmercev { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totlordo { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totlordov { get; set; }

    public int td_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string td_subcommeca { get; set; } = null!;

    public double td_codcena { get; set; }

    public int td_abi { get; set; }

    public int td_cab { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_blocco { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_confermato { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_rilasciato { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_aperto { get; set; } = null!;

    public short td_magimp { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? td_banc1 { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? td_banc2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_sospeso { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string td_soloasa { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime td_ultagg { get; set; }

    public short td_vettor2 { get; set; }

    [Column(TypeName = "money")]
    public decimal td_bolliv { get; set; }

    [Column(TypeName = "money")]
    public decimal td_speincv { get; set; }

    [Column(TypeName = "money")]
    public decimal td_pagatov { get; set; }

    [Column(TypeName = "money")]
    public decimal td_abbuonov { get; set; }

    [Column(TypeName = "money")]
    public decimal td_totomagv { get; set; }

    public int td_ccambiati { get; set; }

    [Column(TypeName = "money")]
    public decimal td_speimb { get; set; }

    [Column(TypeName = "money")]
    public decimal td_speimbv { get; set; }

    public short td_codbanc { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string td_opnome { get; set; } = null!;

    public short td_annotco { get; set; }

    public short td_codstag { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string td_codcfam { get; set; } = null!;

    public int td_codchia { get; set; }

    public int td_codattp { get; set; }

    public int td_contfatt { get; set; }
}
