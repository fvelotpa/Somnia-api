using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codart", "tt_codmaga", "tt_fase", "tt_commeca", "codditt")]
[Table("TTSTSCHEA")]
public partial class TTSTSCHEA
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
    public string tt_codart { get; set; } = null!;

    [Key]
    public short tt_codmaga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_esistp { get; set; }

    [Key]
    public short tt_fase { get; set; }

    /// <summary>
    /// non usato, per ora...
    /// </summary>
    [Key]
    public int tt_commeca { get; set; }
}
