using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ts_codtest", "codditt")]
[Table("nntesti")]
public partial class nntesti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ts_codtest { get; set; }

    /// <summary>
    /// descr dell&apos;uso del testo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ts_destest { get; set; }

    /// <summary>
    /// testo
    /// </summary>
    [Unicode(false)]
    public string? ts_testo { get; set; }
}
