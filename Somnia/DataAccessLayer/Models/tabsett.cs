using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Settori (dei centri di CA)
/// </summary>
[PrimaryKey("tb_codsett", "codditt")]
[Table("tabsett")]
public partial class tabsett
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Settore C.A.
    /// </summary>
    [Key]
    public short tb_codsett { get; set; }

    /// <summary>
    /// Descrizione Settore C.A.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_dessett { get; set; }
}
