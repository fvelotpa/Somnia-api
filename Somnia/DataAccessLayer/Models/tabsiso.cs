using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Situazione società
/// </summary>
[Table("tabsiso")]
public partial class tabsiso
{
    /// <summary>
    /// Codice situazione società
    /// </summary>
    [Key]
    public short tb_codsiso { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_dessiso { get; set; }
}
