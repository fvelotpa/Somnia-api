using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Stato società
/// </summary>
[Table("tabstso")]
public partial class tabstso
{
    /// <summary>
    /// Codice stato società
    /// </summary>
    [Key]
    public short tb_codstso { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstso { get; set; }
}
