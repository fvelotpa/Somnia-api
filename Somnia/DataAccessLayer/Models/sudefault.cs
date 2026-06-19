using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori Default Business Social (SU)
/// </summary>
[Table("sudefault")]
[Index("spt_coperat", Name = "sudefault_sc_coperat")]
public partial class sudefault
{
    /// <summary>
    /// Operatore di business
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string spt_coperat { get; set; } = null!;

    /// <summary>
    /// Può fare commenti Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_cancomm { get; set; } = null!;

    /// <summary>
    /// Può dire mi piace Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_canilike { get; set; } = null!;

    /// <summary>
    /// Oggetto modificabile Si, No, I=Solo interni ,E=solo esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_canmodi { get; set; } = null!;

    /// <summary>
    /// Notifica su nuovi post Si\No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_notifypost { get; set; } = null!;

    /// <summary>
    /// Notifica su nuovi commenti Si\No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_notifycomm { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi messaggi Si\No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_notifymsg { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi like Si\No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_notifylike { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi file Si\No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_notifyfile { get; set; } = null!;
}
