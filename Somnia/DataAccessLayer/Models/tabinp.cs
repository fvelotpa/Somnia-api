using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sedi Inps
/// </summary>
public partial class tabinp
{
    /// <summary>
    /// Codice sede Inps
    /// </summary>
    [Key]
    public short tb_codinps { get; set; }

    /// <summary>
    /// Località
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desinps { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_provinps { get; set; }
}
