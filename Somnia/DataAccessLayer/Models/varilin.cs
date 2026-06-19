using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "vvl_codvari", "vvl_valvari", "vvl_codling")]
[Table("varilin")]
public partial class varilin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo variante
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string vvl_codvari { get; set; } = null!;

    /// <summary>
    /// Valore variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string vvl_valvari { get; set; } = null!;

    /// <summary>
    /// Cod. Lingua
    /// </summary>
    [Key]
    public short vvl_codling { get; set; }

    /// <summary>
    /// Descr. in lingua variante
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? vvl_desvvar { get; set; }
}
