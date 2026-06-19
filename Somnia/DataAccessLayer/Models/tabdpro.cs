using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettagli descrittivi promozioni
/// </summary>
[PrimaryKey("tb_coddpro", "codditt")]
[Table("tabdpro")]
public partial class tabdpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice dett. prom.
    /// </summary>
    [Key]
    public short tb_coddpro { get; set; }

    /// <summary>
    /// Descrizione dettaglio prom.
    /// </summary>
    [Unicode(false)]
    public string? tb_desdpro { get; set; }
}
