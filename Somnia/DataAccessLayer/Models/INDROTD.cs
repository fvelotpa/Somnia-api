using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "in_codart", "in_fase", "in_magaz", "in_tipmag", "in_causale", "in_aammgg")]
[Table("INDROTD")]
public partial class INDROTD
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string in_codart { get; set; } = null!;

    [Key]
    public short in_fase { get; set; }

    [Key]
    public short in_magaz { get; set; }

    [Key]
    public short in_tipmag { get; set; }

    [Key]
    public short in_causale { get; set; }

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime in_aammgg { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_carico { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_scarico { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_esistenza { get; set; }

    public int in_giorni { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_progr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_vendite { get; set; }
}
