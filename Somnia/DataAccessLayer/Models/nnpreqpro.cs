using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Listino x qual. prof. associata ad un prepagato a ticket-valore
/// </summary>
[PrimaryKey("nnd_numprep", "nnd_codqpro", "codditt")]
[Table("nnpreqpro")]
public partial class nnpreqpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero prepagato
    /// </summary>
    [Key]
    public int nnd_numprep { get; set; }

    /// <summary>
    /// cod. qualif. prof.
    /// </summary>
    [Key]
    public short nnd_codqpro { get; set; }

    /// <summary>
    /// prezzo un. ora
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnd_prezzoun { get; set; }
}
