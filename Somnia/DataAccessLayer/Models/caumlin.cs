using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali di magazzino in lingua
/// </summary>
[PrimaryKey("tl_codcaum", "tl_codling")]
[Table("caumlin")]
public partial class caumlin
{
    /// <summary>
    /// Codice Causale
    /// </summary>
    [Key]
    public short tl_codcaum { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descrizione pagamento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_descaum { get; set; }
}
