using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "le_tipork", "le_anno", "le_serie", "le_numord", "le_riga", "le_fase", "le_codcent", "codditt")]
[Table("TTOLDAES")]
public partial class TTOLDAE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// tipo rk
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string le_tipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short le_anno { get; set; }

    /// <summary>
    /// serie ordine lav.
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string le_serie { get; set; } = null!;

    /// <summary>
    /// n. ordine di lav.
    /// </summary>
    [Key]
    public int le_numord { get; set; }

    /// <summary>
    /// riga ordine di lavoraz.
    /// </summary>
    [Key]
    public int le_riga { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short le_fase { get; set; }

    /// <summary>
    /// centro
    /// </summary>
    [Key]
    public short le_codcent { get; set; }

    /// <summary>
    /// cod. art da produrre (codart)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string le_codart { get; set; } = null!;

    /// <summary>
    /// tempo totale di attrezzaggio previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_tempattpr { get; set; }

    /// <summary>
    /// tempo totale di esecuzione previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_tempesepr { get; set; }

    /// <summary>
    /// Tempo riferito all&apos;unità di prodotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_tempattmo { get; set; }

    /// <summary>
    /// Tempo operai per unità di prodotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_tempesemo { get; set; }

    /// <summary>
    /// Quantità prevista da lavorare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_qtapr { get; set; }

    /// <summary>
    /// Quantità  già assegnata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal le_qtaass { get; set; }

    /// <summary>
    /// data consegna (per la priorità di assegnazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime le_datcons { get; set; }

    /// <summary>
    /// n. operai necessari per la lav di quell&apos;art. (da div. di tempi su cicli)
    /// </summary>
    public short le_noperainec { get; set; }

    /// <summary>
    /// data testata ordine (per validità di cicli)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime le_datord { get; set; }
}
