using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "in_codart", "in_fase", "in_magaz")]
[Table("INDROTA")]
public partial class INDROTum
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

    [Column(TypeName = "datetime")]
    public DateTime in_dataelab { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime in_dataini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime in_datafin { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_carichi { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_scarichi { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_giacmed { get; set; }

    public int in_giorni { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_tournover { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_indrot { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_vendite { get; set; }
}
