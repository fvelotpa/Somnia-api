using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzdispsca")]
[Index("ttd_codart", "ttd_codmaga", "ttd_datcons", "ttd_commeca", "ttd_lotto", "ttd_codclie", Name = "zzdispsca_IndiceSec")]
public partial class zzdispsca
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    [Key]
    public int ttd_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ttd_codart { get; set; } = null!;

    public short ttd_codmaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ttd_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ttd_tipork { get; set; } = null!;

    public int ttd_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ttd_serie { get; set; }

    public int ttd_numord { get; set; }

    public int ttd_riga { get; set; }

    public int ttd_progrol { get; set; }

    public int ttd_progrlp { get; set; }

    public int ttd_progrpv { get; set; }

    public int ttd_lotto { get; set; }

    public int ttd_commeca { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ttd_unmis { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string ttd_ump { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_quant { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string ttd_subcommeca { get; set; } = null!;

    public int ttd_codclie { get; set; }

    /// <summary>
    /// Progressivo di ZZFABPRI oppure 0
    /// </summary>
    public int ttd_progrfp { get; set; }

    /// <summary>
    /// Progressivo di ZZFABSEC oppure 0
    /// </summary>
    public int ttd_progrfs { get; set; }

    /// <summary>
    /// D = Disponibilità iniziali, Z = Tutti gli altri
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttd_tipo { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? ttd_descr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ttd_descr2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_misura1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_misura2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_misura3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ttd_datord { get; set; }

    /// <summary>
    /// commessa solo per ordine/impegno
    /// </summary>
    public int ttd_commecaord { get; set; }

    /// <summary>
    /// sottocommessa solo per ordine/impegno
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ttd_subcommeord { get; set; } = null!;

    /// <summary>
    /// cod. conto 1
    /// </summary>
    public int ttd_conto1 { get; set; }

    /// <summary>
    /// cod. conto 2
    /// </summary>
    public int ttd_conto2 { get; set; }

    /// <summary>
    /// task id della commessa
    /// </summary>
    public int ttd_taskid { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_quantass { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_colliass { get; set; }

    /// <summary>
    /// 0=aperto , 1=chiuso
    /// </summary>
    public short ttd_aperti { get; set; }

    public short ttd_faseterz { get; set; }

    /// <summary>
    /// polit riordino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttd_polriord { get; set; } = null!;

    /// <summary>
    /// Scorta minima (quantita&apos;)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_scomin { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_scomax { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_minord { get; set; }

    /// <summary>
    /// Sottolotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_sublotto { get; set; }

    /// <summary>
    /// Lotto massimo per far scattare una nuova riga di riordino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_maxlotto { get; set; }

    /// <summary>
    /// giorno di raggruppamento in mrp (da 1 a 7 per la settimana, ecc)
    /// </summary>
    public short ttd_ggragg { get; set; }

    /// <summary>
    /// Periodo per ragg. : giorno, settimana, decade, quandic, mese, bimestre, trimestre, quadrim(R) , semestre (U), anno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttd_perragg { get; set; } = null!;

    /// <summary>
    /// data consegna posticipo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttd_datpost { get; set; }

    /// <summary>
    /// proposta d&apos;ordine generata
    /// </summary>
    public int ttd_progroln { get; set; }

    /// <summary>
    /// Scorta di sicurezza (per ricalcolo scotamin/ROP) (ANCORA NON USATO )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttd_scosic { get; set; }

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ttd_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short ttd_tcindtagl { get; set; }

    /// <summary>
    /// data ult. agg. (da movord)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ttd_ultagg { get; set; }

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttd_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttd_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttd_noann { get; set; } = null!;

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short ttd_codstab { get; set; }
}
