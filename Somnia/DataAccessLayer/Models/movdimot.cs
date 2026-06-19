using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe fattori moltiplicativi (T)  (CP3)
/// </summary>
[PrimaryKey("mdc_codart", "mdc_coddb", "mdc_riga", "mdc_progr", "codditt")]
[Table("movdimot")]
[Index("mdc_coddb", Name = "movdimot_keysec")]
public partial class movdimot
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. art. T
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdc_codart { get; set; } = null!;

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdc_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_riga { get; set; }

    /// <summary>
    /// identificativo  singola condizione (0 se rk sotto movdis, cioè relativo a legame chiuso)
    /// </summary>
    [Key]
    public int mdc_progr { get; set; }

    /// <summary>
    /// quantità di impiego calcolata automaticamente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_qtaimp { get; set; }
}
