using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Voci Finanziarie gruppi
/// </summary>
[Table("tabvfgr")]
public partial class tabvfgr
{
    /// <summary>
    /// Cod.gruppo voci finanziarie
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codvfgr { get; set; } = null!;

    /// <summary>
    /// Descrizione gruppo voce finanziaria
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desvfgr { get; set; }

    /// <summary>
    /// la voce finanziaria deve essere utilizzata per determinare il cash flow operativo (S) oppure no (N) normalmente S solo su voci collegate a cli/forn
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flcashflow { get; set; } = null!;
}
