using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella liquidazioni
/// </summary>
[Table("tabcliq")]
public partial class tabcliq
{
    /// <summary>
    /// Codice liquidazione
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcliq { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_descliq { get; set; } = null!;
}
