using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Accessi per utente/ditta
/// </summary>
[PrimaryKey("opcr_opnome", "opcr_alopnome", "codditt")]
[Table("acccrm")]
public partial class acccrm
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
    /// altro operatore (o se stesso)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string opcr_alopnome { get; set; } = null!;

    /// <summary>
    /// Abilitato vedere dati crm sulla ditta S/N,CIOè I LEAD DI DI ALOPNOME
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opcr_crmvis { get; set; } = null!;

    /// <summary>
    /// Abilitato modificare dati crm sulla ditta S/N, cioè i leads di alopnome
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opcr_crmmod { get; set; } = null!;
}
