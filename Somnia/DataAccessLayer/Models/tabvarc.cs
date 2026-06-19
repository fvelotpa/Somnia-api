using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella varianti di configurazione (CP2)
/// </summary>
[PrimaryKey("tb_codvarc", "codditt")]
[Table("tabvarc")]
public partial class tabvarc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. variante configuratore
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codvarc { get; set; } = null!;

    /// <summary>
    /// Descr. variante configuratore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desvarc { get; set; }

    /// <summary>
    /// Obbligo di selezione casella
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obblsel { get; set; } = null!;
}
