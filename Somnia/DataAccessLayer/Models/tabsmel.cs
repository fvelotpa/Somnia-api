using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi elenchi import/export (RSM)
/// </summary>
[PrimaryKey("tb_codsmel", "tb_numsmel", "codditt")]
[Table("tabsmel")]
public partial class tabsmel
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo elenco
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codsmel { get; set; } = null!;

    /// <summary>
    /// Numero elenco
    /// </summary>
    [Key]
    public short tb_numsmel { get; set; }

    /// <summary>
    /// Descrizione elenco
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_dessmel { get; set; }

    /// <summary>
    /// Data ultima registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulele { get; set; }

    /// <summary>
    /// Numero ultima registrazione
    /// </summary>
    public int tb_numulele { get; set; }

    /// <summary>
    /// Tipo merce
    /// </summary>
    public short tb_tipmercel { get; set; }

    /// <summary>
    /// Con IVA
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_conivael { get; set; } = null!;
}
