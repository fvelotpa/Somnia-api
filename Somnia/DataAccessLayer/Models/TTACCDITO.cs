using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "opdi_opnome", "instid")]
[Table("TTACCDITO")]
public partial class TTACCDITO
{
    [Key]
    public int instid { get; set; }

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
    public string opdi_opnome { get; set; } = null!;

    /// <summary>
    /// Abilitato S/N, sempre N per disabilitare!
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_abilit { get; set; } = null!;

    /// <summary>
    /// Abilitato vedere dati crm sulla ditta S/N, &apos; NEW 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_crmvis { get; set; } = null!;

    /// <summary>
    /// Abilitato modificare dati crm sulla ditta S/N,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_crmmod { get; set; } = null!;

    /// <summary>
    /// Accesso ai fornitori :  S/N (S=vede e modifica anche i fornitori e dati fornitori N=no )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_amm { get; set; } = null!;

    /// <summary>
    /// cod. agente nella ditta (potrebbe anche non esserci .. quello di organig sparire forse ..)
    /// </summary>
    public short opdi_codcage { get; set; }

    /// <summary>
    /// descr agente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? opdi_descage { get; set; }
}
