using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codposi")]
[Table("tabposi")]
public partial class tabposi
{
    /// <summary>
    /// Cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Posizione
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codposi { get; set; } = null!;

    /// <summary>
    /// Descriz. Posizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desposi { get; set; }
}
