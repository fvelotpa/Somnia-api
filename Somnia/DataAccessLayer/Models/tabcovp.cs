using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contropartite Vendite/Acquisti ass. al p.dei conti
/// </summary>
[PrimaryKey("tb_codcovp", "tb_codpcon")]
[Table("tabcovp")]
public partial class tabcovp
{
    /// <summary>
    /// cod p.dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice Contropartita
    /// </summary>
    [Key]
    public short tb_codcovp { get; set; }

    /// <summary>
    /// descr. contopr.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descovp { get; set; }

    /// <summary>
    /// Conto di contropartita CG
    /// </summary>
    public int tb_concove { get; set; }

    /// <summary>
    /// Conto di CA associata
    /// </summary>
    public int tb_concova { get; set; }
}
