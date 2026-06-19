using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sedi Inail
/// </summary>
[Table("tabinai")]
public partial class tabinai
{
    /// <summary>
    /// Codice sede Inail
    /// </summary>
    [Key]
    public int tb_codinai { get; set; }

    /// <summary>
    /// Località
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desinai { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_provinai { get; set; }
}
