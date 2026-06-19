using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Data affitto cespite
/// </summary>
[PrimaryKey("codditt", "af_codcesp", "af_datini")]
[Table("afficesp")]
public partial class afficesp
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cespite
    /// </summary>
    [Key]
    public int af_codcesp { get; set; }

    /// <summary>
    /// Data inizio affitto
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime af_datini { get; set; }

    /// <summary>
    /// Data fine affitto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime af_datfin { get; set; }
}
