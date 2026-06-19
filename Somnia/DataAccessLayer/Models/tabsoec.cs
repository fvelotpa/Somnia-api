using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Status ordine e-commerce
/// </summary>
[PrimaryKey("codditt", "tb_codsoec")]
[Table("tabsoec")]
public partial class tabsoec
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice status
    /// </summary>
    [Key]
    public int tb_codsoec { get; set; }

    /// <summary>
    /// Descrizione status
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dessoec { get; set; }

    /// <summary>
    /// Status predefinito (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_soecpredef { get; set; } = null!;
}
