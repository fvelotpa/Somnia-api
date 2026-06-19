using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "csl_annocoll", "csl_progrcoll", "csl_sottolotto", "codditt")]
[Table("TTCOLLSOTL")]
public partial class TTCOLLSOTL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    /// unbound
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? csl_destdif { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? csl_note { get; set; }
}
