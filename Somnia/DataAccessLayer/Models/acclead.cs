using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Accessi per utente/ditta
/// </summary>
[PrimaryKey("opcr_codlead", "codditt", "opcr_opnome")]
[Table("acclead")]
public partial class acclead
{
    /// <summary>
    /// Cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Nome utente
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string opcr_opnome { get; set; } = null!;

    /// <summary>
    /// cod lead
    /// </summary>
    [Key]
    public int opcr_codlead { get; set; }

    /// <summary>
    /// Abilitato vedere dati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opcr_crmvis { get; set; } = null!;

    /// <summary>
    /// Abilitato modificare dati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opcr_crmmod { get; set; } = null!;
}
