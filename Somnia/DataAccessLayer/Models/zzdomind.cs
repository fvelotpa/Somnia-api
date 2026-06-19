using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzdomind")]
public partial class zzdomind
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// (NB: usato per la commessa del task solo sui rk con fa_taskid &lt;&gt; 0 Rel 12 estensioni PM)
    /// </summary>
    public int instid { get; set; }

    [Key]
    public int tti_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tti_codart { get; set; } = null!;

    public short tti_codmaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tti_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tti_tipork { get; set; } = null!;

    public short tti_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tti_serie { get; set; } = null!;

    public int tti_numord { get; set; }

    public int tti_riga { get; set; }

    public int tti_progrlp { get; set; }

    public int tti_progrpv { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tti_coddb { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tti_tipoopz { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tti_unmis { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tti_ump { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tti_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tti_quant { get; set; }

    public int tti_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string tti_subcommeca { get; set; } = null!;

    public int tti_codclie { get; set; }

    public int tti_lotto { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tti_datord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tti_descr1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tti_misura1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tti_misura2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tti_misura3 { get; set; }

    public int tti_progrol { get; set; }

    public int tti_fase1 { get; set; }

    public int tti_fase2 { get; set; }

    /// <summary>
    /// task id della commessa
    /// </summary>
    public int tti_taskid { get; set; }

    public short tti_faseterz { get; set; }

    /// <summary>
    /// cod. p.finito padre (per espl. db)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tti_codpf { get; set; }

    /// <summary>
    /// Data validità DB (per espl. db)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tti_dtvaldb { get; set; }

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tti_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short tti_tcindtagl { get; set; }

    /// <summary>
    /// in esaurimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tti_inesaur { get; set; } = null!;

    /// <summary>
    /// articolo sostitutivo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tti_codartabb { get; set; }

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tti_disbas { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tti_disbasvers { get; set; } = null!;

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short tti_codstab { get; set; }
}
