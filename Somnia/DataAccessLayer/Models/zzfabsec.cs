using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzfabsec")]
[Index("ttn_codart", "ttn_codmaga", "ttn_datcons", Name = "zzfabsec_Second")]
public partial class zzfabsec
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// (NB: usato per la commessa del task solo sui rk con fa_taskid &lt;&gt; 0 Rel 12 estensioni PM)
    /// </summary>
    public int instid { get; set; }

    /// <summary>
    /// Progressivo ZZFABSEC
    /// </summary>
    [Key]
    public int ttn_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ttn_codart { get; set; } = null!;

    /// <summary>
    /// Magazzino di destinazione o provenienza
    /// </summary>
    public short ttn_codmaga { get; set; }

    /// <summary>
    /// Data cons. materiale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttn_datcons { get; set; }

    /// <summary>
    /// P=Primario, S=Secondario
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_tipmaga { get; set; } = null!;

    /// <summary>
    /// Data massima ordine di ttn_codart
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttn_datord { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ttn_unmis { get; set; } = null!;

    /// <summary>
    /// UMP
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ttn_ump { get; set; } = null!;

    /// <summary>
    /// Colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_colli { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_quant { get; set; }

    /// <summary>
    /// Commessa di validità legame
    /// </summary>
    public int ttn_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string ttn_subcommeca { get; set; } = null!;

    /// <summary>
    /// Data validità legame per MOVDIS
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ttn_datval { get; set; }

    /// <summary>
    /// Cliente di validità legame per MOVDIS
    /// </summary>
    public int ttn_codclie { get; set; }

    /// <summary>
    /// Colli assegnati sul magazzino ttn_codmaga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_colass { get; set; }

    /// <summary>
    /// Quantità assegnate sul magazzino ttn_codmaga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_qtaass { get; set; }

    /// <summary>
    /// Colli netti da produrre o ordinare sul magazzino ttn_codmaga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_colnett { get; set; }

    /// <summary>
    /// Quantità nette da produrre o ordinare sul magazzino ttn_codmaga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_qtanett { get; set; }

    /// <summary>
    /// Magazzino dove devono essere impegnati i materiali per produrre ttn_codart
    /// </summary>
    public short ttn_magimp { get; set; }

    /// <summary>
    /// SL = Semilavorato; MP = Materia prima
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ttn_tipo { get; set; } = null!;

    /// <summary>
    /// Riferimento progressivo ad un altro record di ZZFABSEC oppure 0
    /// </summary>
    public int ttn_progfabsec { get; set; }

    /// <summary>
    /// Riferimento riga magazzino Prim -&gt; Sec, Sec. -&gt; Prim.
    /// </summary>
    public int ttn_rifriga { get; set; }

    /// <summary>
    /// Qta strettamente necessaria
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_qtaneces { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_misura1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_misura2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttn_misura3 { get; set; }

    /// <summary>
    /// Fascia livello (MP=Null) &apos;Low-level code (Null Allowed !!!)
    /// </summary>
    public short? ttn_fascialiv { get; set; }

    /// <summary>
    /// commessa solo per ordine/impegno &apos;Low-level code (track)
    /// </summary>
    public int ttn_commecaord { get; set; }

    /// <summary>
    /// sottocommessa solo per ordine/impegno &apos;Low-level code (track)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ttn_subcommeord { get; set; } = null!;

    /// <summary>
    /// Cod. padre imm. superiore &apos;Low Level Code
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ttn_codpadre { get; set; } = null!;

    /// <summary>
    /// Cod. padre finale &apos;Low Level Code
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ttn_codpadref { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ttn_tipork { get; set; } = null!;

    public short ttn_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ttn_serie { get; set; } = null!;

    public int ttn_numord { get; set; }

    public int ttn_riga { get; set; }

    public int ttn_progrlp { get; set; }

    public int ttn_progrpv { get; set; }

    /// <summary>
    /// Magazzino padre
    /// </summary>
    public short ttn_codmagapadr { get; set; }

    /// <summary>
    /// Magazzino ulteriore articolo
    /// </summary>
    public short ttn_ultmaga { get; set; }

    /// <summary>
    /// Magazzino ulteriore padre
    /// </summary>
    public short ttn_ultmagapadr { get; set; }

    /// <summary>
    /// Provenienza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_proven { get; set; } = null!;

    /// <summary>
    /// livello corrente
    /// </summary>
    public short ttn_liv { get; set; }

    /// <summary>
    /// Se K=configurato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_gesvarroot { get; set; } = null!;

    /// <summary>
    /// Se K=configurato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_gesvarpadr { get; set; } = null!;

    /// <summary>
    /// tipo opz. root
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_tiporoot { get; set; } = null!;

    /// <summary>
    /// tipo opz. padre
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_tipopadr { get; set; } = null!;

    /// <summary>
    /// Flag interr. albero/phantom
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_interralb { get; set; } = null!;

    /// <summary>
    /// Riga progr. FABSEC
    /// </summary>
    public int ttn_rigaprogr { get; set; }

    /// <summary>
    /// Riga progr. FABSEC succ
    /// </summary>
    public int ttn_progrfb { get; set; }

    /// <summary>
    /// valore progressivo accumulato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ttn_valore { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ttn_datiniz { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ttn_ordmax { get; set; }

    public short ttn_totgg { get; set; }

    public int ttn_progrol { get; set; }

    public short ttn_magroot { get; set; }

    /// <summary>
    /// rag soc ordine se fabb. prim
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttn_descr1 { get; set; }

    /// <summary>
    /// Magazzino normale
    /// </summary>
    public short ttn_magnorm { get; set; }

    public int ttn_fase1 { get; set; }

    public int ttn_fase2 { get; set; }

    /// <summary>
    /// task id della commessa
    /// </summary>
    public int ttn_taskid { get; set; }

    public short ttd_magnett { get; set; }

    public short ttn_faseterz { get; set; }

    /// <summary>
    /// cod. p.finito padre (per espl. db)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttn_codpf { get; set; }

    /// <summary>
    /// Data validità DB (per espl. db)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttn_dtvaldb { get; set; }

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ttn_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short ttn_tcindtagl { get; set; }

    /// <summary>
    /// Descr.  taglia del padre
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ttn_tctagliap { get; set; } = null!;

    /// <summary>
    /// Indice taglia del padre
    /// </summary>
    public short ttn_tcindtaglp { get; set; }

    /// <summary>
    /// Descr.  taglia del padre finale (root)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ttn_tctagliapf { get; set; } = null!;

    /// <summary>
    /// Indice taglia del padre (rroot)
    /// </summary>
    public short ttn_tcindtaglpf { get; set; }

    /// <summary>
    /// in esaurimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttn_inesaur { get; set; } = null!;

    /// <summary>
    /// articolo sostitutivo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttn_codartabb { get; set; }

    /// <summary>
    /// fabbisogno abbinato
    /// </summary>
    public int ttn_prograbb { get; set; }

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttn_disbas { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ttn_disbasvers { get; set; } = null!;

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short ttn_codstab { get; set; }
}
