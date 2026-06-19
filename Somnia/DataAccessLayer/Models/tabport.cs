using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi di porto (modalità di resa)
/// </summary>
[PrimaryKey("tb_codport", "codditt")]
[Table("tabport")]
public partial class tabport
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Porto
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codport { get; set; } = null!;

    /// <summary>
    /// Descrizione Porto
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desport { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_addclie { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perctras { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_maxkg { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_import1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_import2 { get; set; }
}
