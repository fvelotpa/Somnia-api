using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tab.SD: Categorie particolari
/// </summary>
[PrimaryKey("tb_codcatp", "tb_anno")]
[Table("tabcatp")]
public partial class tabcatp
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codcatp { get; set; } = null!;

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
    public string? tb_descatp { get; set; }
}
