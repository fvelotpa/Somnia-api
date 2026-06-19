using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe avanzamento task
/// </summary>
[PrimaryKey("pes_commeca", "pes_esecid", "codditt")]
[Table("proesec")]
public partial class proesec
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. commessa
    /// </summary>
    [Key]
    public int pes_commeca { get; set; }

    /// <summary>
    /// Ident. riga proesec
    /// </summary>
    [Key]
    public int pes_esecid { get; set; }

    /// <summary>
    /// Ident del task
    /// </summary>
    public int pes_taskid { get; set; }

    /// <summary>
    /// qta eseguita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_qtaesec { get; set; }

    /// <summary>
    /// lavoro eseguito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_workesec { get; set; }

    /// <summary>
    /// Eseguito a saldo/conto (-&gt;flevas) S=si, N=no V=solo valore Q=solo qta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pes_salcon { get; set; } = null!;

    /// <summary>
    /// % di completamento del lavoro (?)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_pctworkcomp { get; set; }

    /// <summary>
    /// differenza di lavoro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_diffwork { get; set; }

    /// <summary>
    /// lavoro rimanente dopo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_remworkdop { get; set; }

    /// <summary>
    /// differenza di quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_diffqta { get; set; }

    /// <summary>
    /// qta rimanente dopo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pes_remqtadop { get; set; }

    /// <summary>
    /// costo dell&apos;eseguito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pes_costesec { get; set; }

    /// <summary>
    /// data dell&apos;operazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pes_data { get; set; }

    /// <summary>
    /// differenza di costo (= valore - valdisimp)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pes_diffcost { get; set; }

    /// <summary>
    /// costo rim programmato dopo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pes_remcostdop { get; set; }

    /// <summary>
    /// Note (stringa)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? pes_note { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pes_opnome { get; set; }

    /// <summary>
    /// Inserim/storno (+1/-1)
    /// </summary>
    public short pes_segno { get; set; }

    /// <summary>
    /// Tipo riga proesec: M=movmag, O=ordini, L=lav.centri, P=priana, R=rettifica manuale S=rett.man.ordini blank=evas. manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pes_tipork { get; set; } = null!;

    /// <summary>
    /// Tipo rk ord.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pes_ortipork { get; set; }

    /// <summary>
    /// anno ord
    /// </summary>
    public short pes_oranno { get; set; }

    /// <summary>
    /// serie ord
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pes_orserie { get; set; }

    /// <summary>
    /// numero ordine
    /// </summary>
    public int pes_ornum { get; set; }

    /// <summary>
    /// riga ordine
    /// </summary>
    public int pes_orriga { get; set; }

    /// <summary>
    /// Tipo rk movmag/lavcent
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pes_mmtipork { get; set; }

    /// <summary>
    /// anno movmag/lavcent
    /// </summary>
    public short pes_mmanno { get; set; }

    /// <summary>
    /// serie movmag/lavcent
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pes_mmserie { get; set; }

    /// <summary>
    /// numero doc movmag/lavcent
    /// </summary>
    public int pes_mmnum { get; set; }

    /// <summary>
    /// riga movmag/lavcent
    /// </summary>
    public int pes_mmriga { get; set; }

    /// <summary>
    /// riga priana
    /// </summary>
    public int pes_paprogr { get; set; }

    /// <summary>
    /// rigaa di LAVCENT
    /// </summary>
    public int pes_olprogr { get; set; }

    [ForeignKey("pes_commeca, pes_taskid, codditt")]
    [InverseProperty("proesecs")]
    public virtual task task { get; set; } = null!;
}
