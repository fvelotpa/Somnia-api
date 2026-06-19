using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipo sede (x mod.AA7/AA9)
/// </summary>
[Table("tabdsed")]
public partial class tabdsed
{
    /// <summary>
    /// Codice tipo sede
    /// </summary>
    [Key]
    public short tb_coddsed { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desdsed { get; set; } = null!;
}
