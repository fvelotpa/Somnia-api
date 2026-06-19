using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Connessioni tra istanze di Task
/// </summary>
[PrimaryKey("itg_idpadre", "itg_idfiglio")]
[Table("wfitaskger")]
public partial class wfitaskger
{
    /// <summary>
    /// Task padre
    /// </summary>
    [Key]
    public int itg_idpadre { get; set; }

    /// <summary>
    /// Task figlio
    /// </summary>
    [Key]
    public int itg_idfiglio { get; set; }

    /// <summary>
    /// Associazione invalidata a seguito di un rifiuto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string itg_invalidato { get; set; } = null!;
}
