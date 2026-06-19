using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzfabpri")]
[Index("ttl_codart", "ttl_codmaga", "ttl_datcons", "ttl_commeca", "ttl_lotto", "ttl_codclie", Name = "zzfabpri_IndiceSec")]
public partial class zzfabpri
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// (NB: usato per la commessa del task solo sui rk con fa_taskid &lt;&gt; 0 Rel 12 estensioni PM)
    /// </summary>
    public int instid { get; set; }

    [Key]
    public int ttl_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ttl_codart { get; set; } = null!;

    public short ttl_codmaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ttl_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ttl_tipork { get; set; } = null!;

    public short ttl_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ttl_serie { get; set; } = null!;

    public int ttl_numord { get; set; }

    public int ttl_riga { get; set; }

    public int ttl_progrlp { get; set; }

    public int? ttl_progrpv { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ttl_unmis { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string ttl_ump { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_quant { get; set; }

    public int ttl_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string ttl_subcommeca { get; set; } = null!;

    public int ttl_lotto { get; set; }

    public int ttl_codclie { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_colass { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_quantass { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_colnett { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_quantnett { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ttl_datord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ttl_descr1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_misura1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_misura2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttl_misura3 { get; set; }

    public int ttl_progrol { get; set; }

    public int ttl_fase1 { get; set; }

    public int ttl_fase2 { get; set; }

    /// <summary>
    /// task id della commessa
    /// </summary>
    public int ttl_taskid { get; set; }

    public short ttl_faseterz { get; set; }

    /// <summary>
    /// cod. p.finito padre (per espl. db)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttl_codpf { get; set; }

    /// <summary>
    /// Data validità DB (per espl. db)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttl_dtvaldb { get; set; }

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ttl_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short ttl_tcindtagl { get; set; }

    /// <summary>
    /// in esaurimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttl_inesaur { get; set; } = null!;

    /// <summary>
    /// articolo sostitutivo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttl_codartabb { get; set; }

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ttl_disbas { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ttl_disbasvers { get; set; } = null!;

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short ttl_codstab { get; set; }
}
