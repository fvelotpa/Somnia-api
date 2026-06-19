using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codtiba")]
[Table("tabtiba")]
public partial class tabtiba
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Tipo profilo barra
    /// </summary>
    [Key]
    public short tb_codtiba { get; set; }

    /// <summary>
    /// Descr. Tipo profilo barra
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_destiba { get; set; } = null!;

    /// <summary>
    /// Altezza sezione (mm)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_altsez { get; set; }

    /// <summary>
    /// Base sezione (mm)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_basesez { get; set; }

    [InverseProperty("tabtiba")]
    public virtual ICollection<valtiba> valtibas { get; set; } = new List<valtiba>();
}
