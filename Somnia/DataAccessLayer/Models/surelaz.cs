using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("surelaz")]
[Index("sur_relid", Name = "surelaz_sur_relid")]
public partial class surelaz
{
    /// <summary>
    /// id relazione (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int sur_relid { get; set; }

    /// <summary>
    /// id operat
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string sur_opnome { get; set; } = null!;

    /// <summary>
    /// id operat della relazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string sur_opnome2 { get; set; } = null!;

    /// <summary>
    /// Relazione attiva Si\No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sur_attiva { get; set; } = null!;

    /// <summary>
    /// Notifica su nuovi post Si\No\Predefinito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sur_notifypost { get; set; } = null!;

    /// <summary>
    /// Notifica su nuovi commenti Si\No\Predefinito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sur_notifycomm { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi messaggi Si\No\Predefinito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sur_notifymsg { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi like Si\No\Predefinito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sur_notifylike { get; set; } = null!;

    /// <summary>
    /// Notifica nuovi file Si\No\Predefinito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sur_notifyfile { get; set; } = null!;
}
