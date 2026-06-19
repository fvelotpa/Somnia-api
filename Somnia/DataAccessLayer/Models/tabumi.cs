using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Unità di misura
/// </summary>
[PrimaryKey("tb_codumis", "codditt")]
public partial class tabumi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Un misura
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codumis { get; set; } = null!;

    /// <summary>
    /// Cod. un. misura
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desumis { get; set; }

    /// <summary>
    /// numero dei decimali gestiti da questa unità di misura
    /// </summary>
    public short tb_ndec { get; set; }

    /// <summary>
    /// S/N Unità di misura obosleta 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obs { get; set; } = null!;
}
