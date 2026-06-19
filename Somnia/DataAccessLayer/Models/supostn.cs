using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Notifiche per utente sui post (SU)
/// </summary>
[PrimaryKey("sn_coperat", "sn_postid")]
[Table("supostn")]
[Index("sn_coperat", Name = "supostn_sn_coperat")]
[Index("sn_postid", Name = "supostn_spt_postid")]
public partial class supostn
{
    /// <summary>
    /// Operatore di business
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string sn_coperat { get; set; } = null!;

    /// <summary>
    /// id post  (globale del database azienda)
    /// </summary>
    [Key]
    public int sn_postid { get; set; }

    /// <summary>
    /// Notifica nuovi commenti Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sn_notifycomm { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi like Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sn_notifylike { get; set; } = null!;

    /// <summary>
    /// Notifica modifiche ai file Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sn_notifymod { get; set; } = null!;
}
