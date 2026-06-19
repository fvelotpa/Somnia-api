using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "vv_codvari", "vv_valvari", "codditt")]
[Table("TTVALVARI")]
public partial class TTVALVARI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. tipo variante
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string vv_codvari { get; set; } = null!;

    /// <summary>
    /// Valore variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string vv_valvari { get; set; } = null!;

    /// <summary>
    /// descr. valore variante
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? vv_desvvar { get; set; }
}
