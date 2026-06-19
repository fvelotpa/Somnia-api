using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipologie cespiti
/// </summary>
[Table("tabtpce")]
public partial class tabtpce
{
    /// <summary>
    /// Cod.tipologia cespiti
    /// </summary>
    [Key]
    public short tb_codtpce { get; set; }

    /// <summary>
    /// Descr.tipologia cespiti
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_destpce { get; set; } = null!;
}
