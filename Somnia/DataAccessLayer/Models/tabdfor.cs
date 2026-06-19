using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella % forfetizzazione
/// </summary>
[Table("tabdfor")]
public partial class tabdfor
{
    /// <summary>
    /// Codice forfetizzazione
    /// </summary>
    [Key]
    public short tb_coddfor { get; set; }

    /// <summary>
    /// Descrizione tipo forfetizzazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desdfor { get; set; } = null!;

    /// <summary>
    /// % forfetizzazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pecforf { get; set; }

    /// <summary>
    /// Da conteggiare nel calcolo del volume d&apos;affari ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flgiroaf { get; set; } = null!;
}
