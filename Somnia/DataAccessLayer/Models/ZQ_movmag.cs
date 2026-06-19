using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_movmag")]
public partial class ZQ_movmag
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    public short mm_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    public int mm_numdoc { get; set; }

    public int mm_riga { get; set; }

    public short mm_magaz { get; set; }

    public short mm_magaz2 { get; set; }

    public short mm_causale { get; set; }

    public short mm_causale2 { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    public double mm_colli { get; set; }

    public double mm_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_prezzo { get; set; }

    public double mm_scont1 { get; set; }

    public double mm_scont2 { get; set; }

    public double mm_scont3 { get; set; }

    public short mm_codiva { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_preziva { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_prezvalc { get; set; }

    public short mm_controp { get; set; }

    public double mm_provv { get; set; }

    public int mm_commen { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flelab { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flcom { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flstat { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_ortipo { get; set; }

    public short mm_oranno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_orserie { get; set; }

    public int mm_ornum { get; set; }

    public int mm_orriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_salcon { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? mm_matric { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_stasino { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mm_prelist { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? mm_codnomc { get; set; }

    public double mm_massakg { get; set; }

    public double mm_massaum2 { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valstat { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? mm_proorig { get; set; }

    public double mm_provv2 { get; set; }

    public double mm_percvst { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    public int mm_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    public double mm_qtadisimp { get; set; }

    public double mm_coldisimp { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valdisimp { get; set; }

    public int mm_lotto { get; set; }

    public double mm_qtafatt { get; set; }

    public double mm_contocontr { get; set; }

    public int mm_codcena { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desint { get; set; }

    public short mm_codvuo { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_vprovv { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_vprovv2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_ump { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? mm_note { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_numpac { get; set; }

    public int mm_codclie { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_prtipo { get; set; }

    public short mm_pranno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_prserie { get; set; }

    public int mm_prnum { get; set; }

    public int mm_prriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cltipo { get; set; }

    public short mm_clanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_clserie { get; set; }

    public int mm_clnum { get; set; }

    public int mm_clriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_nptipo { get; set; }

    public short mm_npanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_npserie { get; set; }

    public int mm_npnum { get; set; }

    public int mm_npriga { get; set; }

    public double mm_npqtadis { get; set; }

    public double mm_npcoldis { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_npvaldis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_npsalcon { get; set; } = null!;

    public double mm_nprcoleva { get; set; }

    public double mm_nprquaeva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_nprflevas { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mm_nprvalore { get; set; }

    public double mm_misura1 { get; set; }

    public double mm_misura2 { get; set; }

    public double mm_misura3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mm_ultagg { get; set; }

    public double mm_perqta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flkit { get; set; } = null!;

    public int mm_ktriga { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_prezivav { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valorev { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valdisimpv { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_numpacv { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_npvaldisv { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_nprvalorev { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_costorel { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mm_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mm_datfin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_actipo { get; set; }

    public short mm_acanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_acserie { get; set; }

    public int mm_acnum { get; set; }

    public double mm_scont4 { get; set; }

    public double mm_scont5 { get; set; }

    public double mm_scont6 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cctipo { get; set; }

    public short mm_ccanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_ccserie { get; set; }

    public int mm_ccnum { get; set; }

    public int mm_ccriga { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_numpex { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flprznet { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_flforf { get; set; } = null!;

    public short mm_verdb { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_umprz { get; set; } = null!;

    public double mm_qtap { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_przp { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_przpval { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_przpiva { get; set; }

    public double mm_qtapdis { get; set; }

    public double mm_npqtapdis { get; set; }

    public double mm_nprqtapeva { get; set; }

    public short mm_fase { get; set; }

    public short mm_codlavo { get; set; }

    public int mm_pmtaskid { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_pmsalcon { get; set; } = null!;

    public double mm_pmqtadis { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_pmvaldis { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mm_ubicaz { get; set; } = null!;

    public short mm_codtpro { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string mm_tctaglia { get; set; } = null!;

    public short mm_tcindtagl { get; set; }
}
