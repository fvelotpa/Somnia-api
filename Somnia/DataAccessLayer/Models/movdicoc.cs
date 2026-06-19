using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe condizioni  distinta base + chiavi (CP3)
/// </summary>
[PrimaryKey("mdk_coddb", "mdk_riga", "mdk_progr", "mdk_codchip", "codditt")]
[Table("movdicoc")]
public partial class movdicoc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdk_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdk_riga { get; set; }

    /// <summary>
    /// progressivo automatico singola condizione
    /// </summary>
    [Key]
    public int mdk_progr { get; set; }

    /// <summary>
    /// Cod. chiave di percorso
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string mdk_codchip { get; set; } = null!;

    /// <summary>
    /// valore chiave
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mdk_valchip { get; set; } = null!;

    [ForeignKey("mdk_coddb, mdk_riga, mdk_progr, codditt")]
    [InverseProperty("movdicocs")]
    public virtual movdicon movdicon { get; set; } = null!;
}
