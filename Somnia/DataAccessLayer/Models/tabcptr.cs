using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie Clienti/Fornitori
/// </summary>
[PrimaryKey("tb_codcptr", "codditt")]
[Table("tabcptr")]
public partial class tabcptr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Concorrente
    /// </summary>
    [Key]
    public short tb_codcptr { get; set; }

    /// <summary>
    /// Descrizione concorrente
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descptr { get; set; }
}
