using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tab.SD: ulteriori categorie
/// </summary>
[PrimaryKey("tb_codultc", "tb_anno")]
[Table("tabultc")]
public partial class tabultc
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codultc { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desultc { get; set; }
}
