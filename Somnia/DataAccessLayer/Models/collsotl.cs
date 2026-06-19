using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sotto-lotti collaudi
/// </summary>
[PrimaryKey("csl_annocoll", "csl_progrcoll", "csl_sottolotto", "codditt")]
[Table("collsotl")]
public partial class collsotl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// anno collaudo
    /// </summary>
    [Key]
    public short csl_annocoll { get; set; }

    /// <summary>
    /// progr. collaudo
    /// </summary>
    [Key]
    public int csl_progrcoll { get; set; }

    /// <summary>
    /// id. sotto-lotto
    /// </summary>
    [Key]
    public int csl_sottolotto { get; set; }

    /// <summary>
    /// Risultato (conforme , non conf. con riserva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string csl_result { get; set; } = null!;

    /// <summary>
    /// qta controllata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal csl_qtacontr { get; set; }

    /// <summary>
    /// cod. tipo difetto principale rilevato
    /// </summary>
    public short csl_codtdif { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? csl_note { get; set; }

    [ForeignKey("csl_annocoll, csl_progrcoll, codditt")]
    [InverseProperty("collsotls")]
    public virtual collaudi collaudi { get; set; } = null!;

    [InverseProperty("collsotl")]
    public virtual ICollection<valcoll> valcolls { get; set; } = new List<valcoll>();
}
