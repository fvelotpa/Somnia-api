using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamento tra le tabelle con le descrizioni in lingua originale e le tabelle con le descrizioni tradotte
/// </summary>
[PrimaryKey("lq_taborig", "lq_tabling")]
[Table("linglinq")]
public partial class linglinq
{
    /// <summary>
    /// Nome della tabella con le descrizioni in lingua del gestionale
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string lq_taborig { get; set; } = null!;

    /// <summary>
    /// Nome della tabella con le descrizioni in lingua straniera
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string lq_tabling { get; set; } = null!;

    /// <summary>
    /// Le traduzioni vengono fatte e distribuite da NTS (S) o dall&apos;utente(N)  S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lq_tradottodants { get; set; } = null!;
}
