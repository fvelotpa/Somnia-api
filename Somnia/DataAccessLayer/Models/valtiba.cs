using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "vl_codtiba", "vl_lungbarra")]
[Table("valtiba")]
public partial class valtiba
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Tipo Barra
    /// </summary>
    [Key]
    public short vl_codtiba { get; set; }

    /// <summary>
    /// Lunghezza barra (mm)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal vl_lungbarra { get; set; }

    /// <summary>
    /// Cod. Articolo barra intera
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string vl_codbarra { get; set; } = null!;

    [ForeignKey("codditt, vl_codtiba")]
    [InverseProperty("valtibas")]
    public virtual tabtiba tabtiba { get; set; } = null!;
}
