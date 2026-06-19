using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Marche prodotti
/// </summary>
[PrimaryKey("tb_codmarc", "codditt")]
[Table("tabmarc")]
public partial class tabmarc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice marca
    /// </summary>
    [Key]
    public short tb_codmarc { get; set; }

    /// <summary>
    /// Descrizione marca
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desmarc { get; set; }
}
