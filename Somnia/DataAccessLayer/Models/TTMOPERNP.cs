using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mn_tipork", "mn_anno", "mn_serie", "mn_numord", "mn_riga", "mn_rigaa", "mn_tcindtagl", "codditt")]
[Table("TTMOPERNP")]
public partial class TTMOPERNP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    public int mn_conto { get; set; }

    public short mn_codagen { get; set; }

    public short mn_codagen2 { get; set; }

    public short mn_tipobf { get; set; }

    public short mn_codpaga { get; set; }

    public short mn_codese { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_tmscont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_tmscont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scopag { get; set; }

    public short mn_valuta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_scorpo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? mn_datapag { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_flspinc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mn_flbolli { get; set; } = null!;

    public int mn_abi { get; set; }

    public int mn_cab { get; set; }

    public int mn_coddest { get; set; }

    public int mn_coddest2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? mn_datord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mn_descr1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? mn_tddatcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_soloasa { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? mn_despaga { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? mn_destpbf { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mn_rating { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mn_banc1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mn_banc2 { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mn_tipork { get; set; } = null!;

    [Key]
    public short mn_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mn_serie { get; set; } = null!;

    [Key]
    public int mn_numord { get; set; }

    [Key]
    public int mn_riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mn_codart { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime mn_datcons { get; set; }

    public short mn_magaz { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_magaz2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mn_unmis { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? mn_descr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_coleva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quaeva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_flevas { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_colpre { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_quapre { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_flevapre { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mn_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_provv { get; set; }

    public short mn_codiva { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mn_preziva { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mn_prezvalc { get; set; }

    public int mn_commen { get; set; }

    [Unicode(false)]
    public string? mn_note { get; set; }

    public short mn_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_stasino { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_provv2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mn_tiporkor { get; set; }

    public short mn_annoor { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mn_serieor { get; set; }

    public int mn_numordor { get; set; }

    public int? mn_rigaor { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mn_prelist { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string mn_codcfam { get; set; } = null!;

    public int mn_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mn_subcommeca { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mn_valore { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_contocontr { get; set; }

    public int mn_codcena { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mn_desint { get; set; }

    public short mn_codvuo { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_vprovv { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_vprovv2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mn_ump { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mn_confermato { get; set; } = null!;

    public int mn_lotto { get; set; }

    /// <summary>
    /// quantita assegnata per movmag
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmquant { get; set; }

    /// <summary>
    /// colli assegnati per movmag
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmcolli { get; set; }

    /// <summary>
    /// saldo/conto per movmag
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_mmflevas { get; set; } = null!;

    /// <summary>
    /// valore messo in bolla ( e valore disimpegno..)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_mmvalore { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_mmvprovv { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_mmvprovv2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmqtadisimp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmcoldisimp { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_mmvaldisimp { get; set; }

    /// <summary>
    /// molt. prezzo/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_perqta { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_pagato { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_pagatov { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_abbuono { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_abbuonov { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_speacc { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_speaccv { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_speimb { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_speimbv { get; set; }

    /// <summary>
    /// altri campi di testata ordine origine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_cambio { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scont6 { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_misura3 { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmmisura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmmisura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_mmmisura3 { get; set; }

    /// <summary>
    /// provv a valore S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flstat { get; set; } = null!;

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int mn_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_pmvaldis { get; set; }

    /// <summary>
    /// valore messo in bolla ( e valore disimpegno..) in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mn_mmvalorev { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mn_ubicaz { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    public short mn_fase { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mn_flkit { get; set; } = null!;

    public int mn_ktriga { get; set; }

    /// <summary>
    /// (per ora non usato : per far più righe da stessa riga di movord; gest dei lotti)
    /// </summary>
    [Key]
    public int mn_rigaa { get; set; }

    /// <summary>
    /// cod. tipo promozione (campagne)
    /// </summary>
    public short mn_codtpro { get; set; }

    /// <summary>
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flprznet { get; set; } = null!;

    /// <summary>
    /// Un. Mis. prezzo:  se S= prezzo rel. a colli (preso da mo_umprz)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mn_umprz { get; set; } = null!;

    /// <summary>
    /// Data ultima modifica testata ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mn_ultagg { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string mn_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    [Key]
    public short mn_tcindtagl { get; set; }

    /// <summary>
    /// Sconto di promozione in % (non gestito RETAIL2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario) in valuta 0 (non utilizzato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scontv { get; set; }

    public short mn_codagen3 { get; set; }

    public short mn_codagen4 { get; set; }

    public short mn_codagen5 { get; set; }

    public int mn_commeca2 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mn_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mn_ubicaz2 { get; set; } = null!;

    /// <summary>
    /// Provvigione a Valore o a Percentuale (&apos;S&apos; = VALORE, &apos;N&apos; = PERCENTUALE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flprov1val { get; set; } = null!;

    /// <summary>
    /// Provvigione a Valore o a Percentuale (&apos;S&apos; = VALORE, &apos;N&apos; = PERCENTUALE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flprov2val { get; set; } = null!;

    /// <summary>
    /// Provvigione a Valore o a Percentuale (&apos;S&apos; = VALORE, &apos;N&apos; = PERCENTUALE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flprov3val { get; set; } = null!;

    /// <summary>
    /// Provvigione a Valore o a Percentuale (&apos;S&apos; = VALORE, &apos;N&apos; = PERCENTUALE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flprov4val { get; set; } = null!;

    /// <summary>
    /// Provvigione a Valore o a Percentuale (&apos;S&apos; = VALORE, &apos;N&apos; = PERCENTUALE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_flprov5val { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_provv3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_provv4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_provv5 { get; set; }

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mn_scopagaf { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_vprovv3 { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_vprovv4 { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_vprovv5 { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_mmvprovv3 { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_mmvprovv4 { get; set; }

    [Column(TypeName = "money")]
    public decimal mn_mmvprovv5 { get; set; }

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mn_codarfo { get; set; }

    /// <summary>
    /// Tipo Documento ordine produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mn_optipo { get; set; } = null!;

    /// <summary>
    /// Anno o.p.
    /// </summary>
    public short mn_opanno { get; set; }

    /// <summary>
    /// Serie o.p.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mn_opserie { get; set; } = null!;

    /// <summary>
    /// Numero o.p.
    /// </summary>
    public int mn_opnum { get; set; }

    /// <summary>
    /// Riga o.p.
    /// </summary>
    public int mn_opriga { get; set; }
}
