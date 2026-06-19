using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_progr", "codditt")]
[Table("TTSTDB")]
[Index("tt_codart", "tt_rigalav", "tt_riga", Name = "TTSTDB_Key2")]
public partial class TTSTDB
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtapadre { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_rigalav { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_riga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string tt_liv { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string tt_codfigli { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tt_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tt_ump { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quantump { get; set; }

    public short tt_codmaga { get; set; }

    public short? tt_ultmaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tt_datcons { get; set; }

    [Unicode(false)]
    public string? tt_note { get; set; }

    public short tt_codcent { get; set; }

    public short tt_fase { get; set; }

    public short tt_codlavo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tt_terzista { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costopz { get; set; }

    public int tt_codterz { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_disegno { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tempatt { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tempese { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tempattmo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tempesemo { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costoun { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costotot { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costoind { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costofisso { get; set; }

    /// <summary>
    /// fase ass. al padre (solo per figli gest. a fasi)
    /// </summary>
    public short tt_fasepadre { get; set; }

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_coddb { get; set; } = null!;

    /// <summary>
    /// descr. figlio (gestito solo per CP3)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desfigli { get; set; }

    /// <summary>
    /// progr. di movdiconv (CP3) (0=a movdis)
    /// </summary>
    public int tt_progrmdcv { get; set; }

    /// <summary>
    /// flag vari per report (solo CP3)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tt_flcp3 { get; set; } = null!;

    /// <summary>
    /// Descr.  taglia del padre, sul impegno
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tt_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia padre,  sul impegno
    /// </summary>
    public short tt_tcindtagl { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string tt_tctagpadre { get; set; } = null!;

    public short tt_tcindpadre { get; set; }

    /// <summary>
    /// Distinta base che verrà esplosa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_distbas { get; set; } = null!;

    /// <summary>
    /// Versione distinta base che verrà esplosa (Se attiva versione distinta)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tt_versdb { get; set; } = null!;

    /// <summary>
    /// Codice Ciclo che verrà esplosa (se attivi cicli esterni)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codcicl { get; set; } = null!;

    /// <summary>
    /// Versione ciclo che verrà esplosa (se attivi cicli esterni e versione distinta)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tt_verscicl { get; set; } = null!;

    /// <summary>
    /// Codice ciclo del padre = codice distinta se non attivi cicli esterni
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codciclpadre { get; set; } = null!;

    /// <summary>
    /// Progressivo della riga padre
    /// </summary>
    public int tt_progrpadre { get; set; }

    /// <summary>
    /// semilavorato fantasma
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_fantasma { get; set; } = null!;

    /// <summary>
    /// Costo sl unitario
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_costoslun { get; set; }

    /// <summary>
    /// Costo sl tot
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_costosltot { get; set; }

    /// <summary>
    /// tempo uomo di attrezzaggio previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tempattu { get; set; }

    /// <summary>
    /// n. operai per attrezzaggio previsto
    /// </summary>
    public short tt_operatt { get; set; }

    /// <summary>
    /// tempo uomo di esecuzione previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tempeseu { get; set; }

    /// <summary>
    /// n. operai per esecuzione previsto
    /// </summary>
    public short tt_operese { get; set; }

    /// <summary>
    /// Posizione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tt_codposi { get; set; } = null!;

    /// <summary>
    /// Costo unitario quota uomo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costounu { get; set; }

    /// <summary>
    /// Costo unitario quota macchina
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costounm { get; set; }

    /// <summary>
    /// Costo totale quota uomo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_costototu { get; set; }

    /// <summary>
    /// Costo totale quota macchina
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_costototm { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    public int tt_commeca { get; set; }
}
