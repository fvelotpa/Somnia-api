using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sedi Enpals
/// </summary>
[Table("tabenpa")]
public partial class tabenpa
{
    /// <summary>
    /// Codice sede Enpals
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codenpa { get; set; } = null!;

    /// <summary>
    /// Località
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desenpa { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_provenpa { get; set; }
}
