using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contropartite Vendite/Acquisti (globale)
/// </summary>
[Table("tabcovg")]
public partial class tabcovg
{
    /// <summary>
    /// Codice Contropartita
    /// </summary>
    [Key]
    public short tb_codcovg { get; set; }

    /// <summary>
    /// Descrizione Contropartita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descovg { get; set; }
}
