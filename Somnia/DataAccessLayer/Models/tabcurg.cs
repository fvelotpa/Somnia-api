using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella uffici registro
/// </summary>
[Table("tabcurg")]
public partial class tabcurg
{
    /// <summary>
    /// Codice ufficio registro
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcurg { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_descurg { get; set; } = null!;
}
