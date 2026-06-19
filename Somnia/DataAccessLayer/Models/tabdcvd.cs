using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettagli voci finanziarie DSCR
/// </summary>
[Table("tabdcvd")]
public partial class tabdcvd
{
    /// <summary>
    /// Codice
    /// </summary>
    [Key]
    public short tb_coddcvd { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desdcvd { get; set; } = null!;

    /// <summary>
    /// Cod. gruppo DSCR (tabdcvg)
    /// </summary>
    public short tb_coddcvg { get; set; }

    /// <summary>
    /// Tipo cash flow N=numeratore D=denominatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcashflow { get; set; } = null!;
}
