using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamenti tra articoli e cicli
/// </summary>
[PrimaryKey("codditt", "arc_codart", "arc_codcicl")]
[Table("artcicli")]
public partial class artcicli
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string arc_codart { get; set; } = null!;

    /// <summary>
    /// Codice Ciclo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string arc_codcicl { get; set; } = null!;
}
