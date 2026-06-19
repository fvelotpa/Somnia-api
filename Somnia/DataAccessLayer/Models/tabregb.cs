using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Numeratori registrazioni di p.nota
/// </summary>
[PrimaryKey("tb_regbdata", "codditt")]
[Table("tabregb")]
public partial class tabregb
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// data registrazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tb_regbdata { get; set; }

    /// <summary>
    /// Progressivo - Ultimo numero utilizzato
    /// </summary>
    public int tb_regbnum { get; set; }
}
