using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamento Reparti e Operatori
/// </summary>
[PrimaryKey("codditt", "ro_codrepa", "ro_opnome")]
[Table("repoperat")]
public partial class repoperat
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice reparto
    /// </summary>
    [Key]
    public int ro_codrepa { get; set; }

    /// <summary>
    /// Nome operatore associato al reparto
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ro_opnome { get; set; } = null!;

    /// <summary>
    /// Priorità degli interventi fatti da quella persona su quel reparto (1: Massima importanza - 5: Importanza minima)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ro_priorita { get; set; } = null!;
}
