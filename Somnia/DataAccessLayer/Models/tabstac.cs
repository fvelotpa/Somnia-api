using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Stato civile
/// </summary>
[Table("tabstac")]
public partial class tabstac
{
    /// <summary>
    /// Codice stato civile
    /// </summary>
    [Key]
    public short tb_codstac { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstac { get; set; }
}
