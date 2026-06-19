using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Connessioni/relazioni tra i Task di un Processo (Gerarchie)
/// </summary>
[PrimaryKey("mtg_idpadre", "mtg_idfiglio")]
[Table("wfmtaskger")]
public partial class wfmtaskger
{
    /// <summary>
    /// Identificativo del modello di task padre
    /// </summary>
    [Key]
    public int mtg_idpadre { get; set; }

    /// <summary>
    /// Identificativo del modello di task figlio
    /// </summary>
    [Key]
    public int mtg_idfiglio { get; set; }

    /// <summary>
    /// Risposta relativa a un nodo decisionale
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mtg_risposta { get; set; }

    /// <summary>
    /// Risposta di Default su Auto-Completamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mtg_default { get; set; } = null!;
}
