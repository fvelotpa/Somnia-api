using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Limitazioni utilizzo statistiche DWH
/// </summary>
[PrimaryKey("dw_coddwim", "codditt", "dw_opnome", "dw_ruolo")]
[Table("dwescl")]
public partial class dwescl
{
    /// <summary>
    /// identificativo ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice statistica
    /// </summary>
    [Key]
    public short dw_coddwim { get; set; }

    /// <summary>
    /// nome dell&apos;operatore (alternativo al ruolo)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string dw_opnome { get; set; } = null!;

    /// <summary>
    /// ruolo operatore (alternativo al nome operatore)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string dw_ruolo { get; set; } = null!;

    /// <summary>
    /// S = l&apos;utente/ruolo può usare la statistica, N = no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_escludi { get; set; } = null!;
}
