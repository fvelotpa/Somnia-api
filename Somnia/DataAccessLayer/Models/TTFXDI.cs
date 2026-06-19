using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_riga")]
[Table("TTFXDI")]
public partial class TTFXDI
{
    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_riga { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tt_codditt { get; set; } = null!;

    /// <summary>
    /// rag sociale ditta
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tt_desditt { get; set; }
}
