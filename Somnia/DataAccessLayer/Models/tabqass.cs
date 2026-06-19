using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tab.SD: qualifica assicurativa
/// </summary>
[PrimaryKey("tb_codqass", "tb_anno")]
[Table("tabqass")]
public partial class tabqass
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codqass { get; set; } = null!;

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
    public string? tb_desqass { get; set; }
}
