using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi impianto
/// </summary>
[PrimaryKey("tb_codtimp", "codditt")]
[Table("tabtimp")]
public partial class tabtimp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod tipo impianto
    /// </summary>
    [Key]
    public short tb_codtimp { get; set; }

    /// <summary>
    /// descr tipo impianto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destimp { get; set; }
}
