using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TI_RIGA", "codditt")]
[Table("TTCASTIVA")]
public partial class TTCASTIVA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short TI_RIGA { get; set; }

    public int TI_CONTO { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string TI_DARAVE { get; set; } = null!;

    public short TI_CODIVA { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal TI_ALIQIVA { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPORTO { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPORTOVAL { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? TI_TIPACQ { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal TI_INDETR { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPONIB { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPONIBVAL { get; set; }

    /// <summary>
    /// Data competenza iva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime TI_dtcomiva { get; set; }

    /// <summary>
    /// Data competenza plafond
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime TI_dtcomplaf { get; set; }

    /// <summary>
    /// decod. conto iva
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? TI_descr1 { get; set; }

    /// <summary>
    /// descr. cod. iva
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? TI_desciva { get; set; }

    /// <summary>
    /// Cod. iva agricola corrispondente
    /// </summary>
    public short ti_codagr { get; set; }

    /// <summary>
    /// Flag per movimento Cee  (M=merci S=servizi) (per intrastat si o no)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ti_flcee { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (O=operatore P=privato S=servizi C=cessioni  autofattura servizi )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ti_flrsm1 { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (N=con addebito di imposta A= senza addebito di imposta S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ti_flrsm2 { get; set; } = null!;

    /// <summary>
    /// Acquisto destinato alla rivendita S/N (per la ventilazione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ti_rivend { get; set; } = null!;

    /// <summary>
    /// Attività mista  (N=non interessa A= altre attività S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ti_mista { get; set; } = null!;

    /// <summary>
    /// Cod. % forfait iva
    /// </summary>
    public short ti_codforf { get; set; }

    /// <summary>
    /// Tipo operazione agricola/coop.agr.
    /// </summary>
    public short ti_topagr { get; set; }
}
