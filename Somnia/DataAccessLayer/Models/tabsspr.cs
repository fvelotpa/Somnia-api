using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Prodotti (SS)
/// </summary>
[PrimaryKey("tb_codsspr", "codditt")]
[Table("tabsspr")]
public partial class tabsspr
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
    /// Descr. prodotto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dessspr { get; set; }

    /// <summary>
    /// di terze parti? (se N = prodotto internamente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_terzep { get; set; } = null!;
}
