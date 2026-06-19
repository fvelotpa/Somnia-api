using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modalità di erogazione (intrastat servizi)
/// </summary>
[Table("taberog")]
public partial class taberog
{
    /// <summary>
    /// Cod. modalità erogazione (intrastat servizi)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_coderog { get; set; } = null!;

    /// <summary>
    /// Descr. modalità erogazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_deserog { get; set; }
}
