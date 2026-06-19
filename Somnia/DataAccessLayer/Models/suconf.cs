using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configurazione Business Social (SU)
/// </summary>
[PrimaryKey("codditt", "sc_coperat")]
[Table("suconf")]
[Index("codditt", Name = "suconf_codditt")]
[Index("sc_coperat", Name = "suconf_sc_coperat")]
public partial class suconf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Operatore di business
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string sc_coperat { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi commenti Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_notifycomm { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi like Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_notifylike { get; set; } = null!;

    /// <summary>
    /// Notifica modifiche ai file Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_notifymod { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi commenti ai proprio messaggi Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_notifymycomm { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi like ai proprio messaggi Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_notifymylike { get; set; } = null!;

    /// <summary>
    /// Notifica modifiche ai file nei proprio messaggi Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_notifymymod { get; set; } = null!;
}
