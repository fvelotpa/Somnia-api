using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Utenti Assegnati al Gruppo di Lavoro Workflow
/// </summary>
[PrimaryKey("ogr_opnome", "ogr_codgruppo")]
[Table("wfopgruppo")]
public partial class wfopgruppo
{
    /// <summary>
    /// Sigla operatore (user-id)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ogr_opnome { get; set; } = null!;

    /// <summary>
    /// Codice del gruppo di lavoro WorkFlow
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ogr_codgruppo { get; set; } = null!;

    /// <summary>
    /// Amministratori di questo gruppo (può essere più di 1)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ogr_admin { get; set; } = null!;
}
