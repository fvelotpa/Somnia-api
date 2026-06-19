using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dìvisioni (CA2)
/// </summary>
[PrimaryKey("tb_coddivi", "codditt")]
[Table("tabdivi")]
[Index("tb_desdivi", Name = "tabdivi_keysec")]
public partial class tabdivi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. divisione
    /// </summary>
    [Key]
    public short tb_coddivi { get; set; }

    /// <summary>
    /// descrizione divisione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desdivi { get; set; }

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo/ecc (per l&apos;applic. degli schemi)
    /// </summary>
    public short tb_codtcdc { get; set; }
}
