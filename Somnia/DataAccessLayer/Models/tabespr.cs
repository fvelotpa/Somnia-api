using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali esiti preventivi
/// </summary>
[PrimaryKey("tb_codespr", "codditt")]
[Table("tabespr")]
public partial class tabespr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod caus. esito preventivo
    /// </summary>
    [Key]
    public short tb_codespr { get; set; }

    /// <summary>
    /// descr esito preventivo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desespr { get; set; }
}
