using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aree applicative (SS)
/// </summary>
[PrimaryKey("tb_codsspr", "tb_codssaa", "codditt")]
[Table("tabssaa")]
public partial class tabssaa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prodotto :
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string tb_codsspr { get; set; } = null!;

    /// <summary>
    /// cod. area applicativa
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssaa { get; set; } = null!;

    /// <summary>
    /// descr area applicativa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desssaa { get; set; } = null!;
}
