using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Release Prodotti (SS)
/// </summary>
[PrimaryKey("tb_codsspr", "tb_codssre", "codditt")]
[Table("tabssre")]
public partial class tabssre
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. prodotto
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string tb_codsspr { get; set; } = null!;

    /// <summary>
    /// id release
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssre { get; set; } = null!;

    /// <summary>
    /// Data e ora label in VSS
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtoralabss { get; set; }

    /// <summary>
    /// Data pubblicazione (solo data)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtpubb { get; set; }
}
