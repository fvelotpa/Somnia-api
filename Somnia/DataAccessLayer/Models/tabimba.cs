using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi imballo
/// </summary>
[PrimaryKey("tb_codimba", "codditt")]
[Table("tabimba")]
public partial class tabimba
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo imballo
    /// </summary>
    [Key]
    public short tb_codimba { get; set; }

    /// <summary>
    /// Descrizione tipo imballo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desimba { get; set; }
}
