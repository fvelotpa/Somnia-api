using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Listini - cost-collection
/// </summary>
[PrimaryKey("tb_codlist", "codditt")]
[Table("tablist")]
public partial class tablist
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice listino
    /// </summary>
    [Key]
    public short tb_codlist { get; set; }

    /// <summary>
    /// Descrizione listino
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_deslist { get; set; }

    /// <summary>
    /// ivato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ivato { get; set; } = null!;

    /// <summary>
    /// Visibile da modulo collegamento e-commerce (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_webvis { get; set; } = null!;
}
