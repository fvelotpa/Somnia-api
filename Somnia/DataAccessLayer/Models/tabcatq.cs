using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie di valutazione
/// </summary>
[PrimaryKey("tb_codcatq", "codditt")]
[Table("tabcatq")]
public partial class tabcatq
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. categoria di valutazione
    /// </summary>
    [Key]
    public short tb_codcatq { get; set; }

    /// <summary>
    /// Descr. categoria di valutazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_descatq { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_min { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_max { get; set; }

    /// <summary>
    /// peso della categoria
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pesocat { get; set; }

    [InverseProperty("tabcatq")]
    public virtual ICollection<attrval> attrvals { get; set; } = new List<attrval>();
}
