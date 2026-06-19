using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Forme (TCO)
/// </summary>
[PrimaryKey("tb_codform", "codditt")]
[Table("tabform")]
public partial class tabform
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice forma
    /// </summary>
    [Key]
    public short tb_codform { get; set; }

    /// <summary>
    /// Descrizione forma
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_desform { get; set; }
}
