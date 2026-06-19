using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "pes_commeca", "pes_esecid")]
[Table("TTPROESEC")]
public partial class TTPROESEC
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    /// Tipo riga proesec: M=movmag, O=ordini, L=ordlist, P=priana, R=rettifica manuale blank=evas. manuale S=rett man ordini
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
    /// Tipo rk movmag
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pes_mmtipork { get; set; }

    /// <summary>
    /// anno movmag
    /// </summary>
    public short pes_mmanno { get; set; }

    /// <summary>
    /// serie movmag
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pes_mmserie { get; set; }

    /// <summary>
    /// numero doc movmag
    /// </summary>
    public int pes_mmnum { get; set; }

    /// <summary>
    /// riga movmag
    /// </summary>
    public int pes_mmriga { get; set; }

    /// <summary>
    /// riga priana
    /// </summary>
    public int pes_paprogr { get; set; }

    /// <summary>
    /// riga ordlist
    /// </summary>
    public int pes_olprogr { get; set; }

    /// <summary>
    /// Elaborato S/N (passato in proesec/tasks)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pes_elabor { get; set; } = null!;

    /// <summary>
    /// Gest. del temporaneo(Esistente, nuovo, sganciato,cancellato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pes_gesttmp { get; set; } = null!;
}
