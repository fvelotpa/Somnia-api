using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Titolo di studio
/// </summary>
public partial class tabtit
{
    /// <summary>
    /// Codice titolo du studio
    /// </summary>
    [Key]
    public short tb_codtits { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destits { get; set; }
}
