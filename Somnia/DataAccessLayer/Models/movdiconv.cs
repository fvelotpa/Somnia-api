using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe conversioni categorie  (CP3)
/// </summary>
[PrimaryKey("mdc_coddb", "mdc_riga", "mdc_codchipdi", "codditt")]
[Table("movdiconv")]
public partial class movdiconv
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdc_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_riga { get; set; }

    /// <summary>
    /// Cod. chiave di percorso disattivata
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string mdc_codchipdi { get; set; } = null!;

    /// <summary>
    /// Cod. chiave di percorso attivata
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mdc_codchipat { get; set; } = null!;
}
