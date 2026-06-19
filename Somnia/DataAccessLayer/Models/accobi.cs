using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Accessi ad obiettivi per utente/ditta
/// </summary>
[PrimaryKey("oba_codobi", "codditt", "oba_opnome")]
[Table("accobi")]
public partial class accobi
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
    public string oba_opnome { get; set; } = null!;

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    [Key]
    public int oba_codobi { get; set; }

    /// <summary>
    /// Abilitato vedere dati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string oba_crmvis { get; set; } = null!;

    /// <summary>
    /// Abilitato modificare dati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string oba_crmmod { get; set; } = null!;
}
