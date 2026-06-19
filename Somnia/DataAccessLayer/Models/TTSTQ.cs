using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_liv1", "tt_liv2", "tt_liv3", "codditt")]
[Table("TTSTQ")]
public partial class TTSTQ
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_liv1 { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_liv2 { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_liv3 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desliv1 { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desliv2 { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desliv3 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tt_unmis { get; set; }

    /// <summary>
    /// qta ricevuta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtaric { get; set; }

    /// <summary>
    /// Qta controllata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtacontr { get; set; }

    /// <summary>
    /// Qta conforme
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtaconf { get; set; }

    /// <summary>
    /// Qta non conforme
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtanonc { get; set; }
}
