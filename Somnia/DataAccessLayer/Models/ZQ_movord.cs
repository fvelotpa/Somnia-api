using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_movord")]
public partial class ZQ_movord
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_tipork { get; set; } = null!;

    public short mo_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_serie { get; set; } = null!;

    public int mo_numord { get; set; }

    public int mo_riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime mo_datcons { get; set; }

    public short mo_magaz { get; set; }

    public double mo_magaz2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mo_unmis { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    public double mo_colli { get; set; }

    public double mo_coleva { get; set; }

    public double mo_quant { get; set; }

    public double mo_quaeva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    public double mo_colpre { get; set; }

    public double mo_quapre { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevapre { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mo_prezzo { get; set; }

    public double mo_scont1 { get; set; }

    public double mo_scont2 { get; set; }

    public double mo_scont3 { get; set; }

    public double mo_provv { get; set; }

    public short mo_codiva { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_preziva { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_prezvalc { get; set; }

    public int mo_commen { get; set; }

    [Column(TypeName = "text")]
    public string? mo_note { get; set; }

    public short mo_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_stasino { get; set; } = null!;

    public double mo_provv2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    public short mo_annoor { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    public int mo_numordor { get; set; }

    public int? mo_rigaor { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_prelist { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string mo_codcfam { get; set; } = null!;

    public int mo_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    public double mo_contocontr { get; set; }

    public int mo_codcena { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desint { get; set; }

    public short mo_codvuo { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_vprovv { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_vprovv2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mo_ump { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_confermato { get; set; } = null!;

    public int mo_lotto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_rilasciato { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_aperto { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_ricimp { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime mo_datconsor { get; set; }

    public int mo_codclie { get; set; }

    public double mo_misura1 { get; set; }

    public double mo_misura2 { get; set; }

    public double mo_misura3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    public double mo_perqta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flkit { get; set; } = null!;

    public int mo_ktriga { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_prezivav { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_valorev { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_valoremm { get; set; }

    public double mo_scont4 { get; set; }

    public double mo_scont5 { get; set; }

    public double mo_scont6 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oatipo { get; set; }

    public short mo_oaanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oaserie { get; set; }

    public int mo_oanum { get; set; }

    public int mo_oariga { get; set; }

    public double mo_oaqtadis { get; set; }

    public double mo_oacoldis { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_oavaldis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_oasalcon { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flelab { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flcom { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flprznet { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flforf { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string mo_matric { get; set; } = null!;

    public short mo_verdb { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mo_umprz { get; set; } = null!;

    public double mo_qtap { get; set; }

    public double mo_qtapeva { get; set; }

    public double mo_qtappre { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_przp { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_przpval { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_przpiva { get; set; }

    public double mo_oaqtapdis { get; set; }

    public short mo_fase { get; set; }

    public short mo_codlavo { get; set; }

    public int mo_pmtaskid { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_pmsalcon { get; set; } = null!;

    public double mo_pmqtadis { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_pmvaldis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oqtipo { get; set; }

    public short mo_oqanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oqserie { get; set; }

    public int mo_oqnum { get; set; }

    public int mo_oqriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_oqsalcon { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string mo_ubicaz { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? mo_codpf { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mo_dtvaldb { get; set; }

    public int mo_oqvers { get; set; }

    public short mo_codtpro { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_autoriz { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime mo_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mo_datfin { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string mo_tctaglia { get; set; } = null!;

    public short mo_tcindtagl { get; set; }
}
