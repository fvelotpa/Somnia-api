using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Impostazionecast.iva causali di contabilita&apos;
/// </summary>
[PrimaryKey("cs_codcauc", "cs_riga")]
[Table("caucsiv")]
public partial class caucsiv
{
    /// <summary>
    /// Codice Causale
    /// </summary>
    [Key]
    public short cs_codcauc { get; set; }

    /// <summary>
    /// riga registrazione
    /// </summary>
    [Key]
    public short cs_riga { get; set; }

    /// <summary>
    /// quale conto iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_poscontiva { get; set; } = null!;

    /// <summary>
    /// cod iva
    /// </summary>
    public short cs_codiva { get; set; }

    /// <summary>
    /// descr. riga
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cs_desriga { get; set; }

    /// <summary>
    /// aiuto riga
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cs_helpriga { get; set; }

    /// <summary>
    /// tipo acquisto
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cs_tipacq { get; set; } = null!;

    /// <summary>
    /// Cod. iva agricola corrispondente
    /// </summary>
    public short cs_codagr { get; set; }

    /// <summary>
    /// Flag per movimento Cee  (M=merci S=servizi) (per intrastat si o no)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_flcee { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (O=operatore P=privato S=servizi C=cessioni  autofattura servizi )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_flrsm1 { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (N=con addebito di imposta A= senza addebito di imposta S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_flrsm2 { get; set; } = null!;

    /// <summary>
    /// Acquisto destinato alla rivendita S/N (per la ventilazione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_rivend { get; set; } = null!;

    /// <summary>
    /// Attività mista  (N=non interessa A= altre attività S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_mista { get; set; } = null!;

    /// <summary>
    /// Cod. % forfait iva
    /// </summary>
    public short cs_codforf { get; set; }

    /// <summary>
    /// Tipo operazione agricola/coop.agr.
    /// </summary>
    public short cs_topagr { get; set; }
}
