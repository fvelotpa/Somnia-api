using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Lista reparti in cui è attiva una promozione
/// </summary>
[PrimaryKey("codditt", "rp_codrepr", "rp_codrere", "rp_codstab")]
[Table("rereprom")]
public partial class rereprom
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice promozione
    /// </summary>
    [Key]
    public int rp_codrepr { get; set; }

    /// <summary>
    /// Codice reparto
    /// </summary>
    [Key]
    public int rp_codrere { get; set; }

    /// <summary>
    /// Codice Stabilimento
    /// </summary>
    [Key]
    public int rp_codstab { get; set; }
}
