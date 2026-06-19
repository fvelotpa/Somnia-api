using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipologie articoli
/// </summary>
[PrimaryKey("tb_codtipa", "codditt")]
[Table("tabtipa")]
public partial class tabtipa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipologia articolo
    /// </summary>
    [Key]
    public short tb_codtipa { get; set; }

    /// <summary>
    /// Descrizione tipologia articolo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destipa { get; set; }

    /// <summary>
    /// Nome DLL dialog per gestione campi speciali
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_dlldialcs { get; set; }

    /// <summary>
    /// Nome classe dialog per gestione campi speciali
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_clsdialcs { get; set; }

    /// <summary>
    /// Nome DLL zoom specializzato
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_dllzoom { get; set; }

    /// <summary>
    /// Nome Classe zoom specializzato
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_clszoom { get; set; }

    /// <summary>
    /// Nome DLL child per gestione anagrafica speciale
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_dllgesans { get; set; }

    /// <summary>
    /// Nome classe child per gestione anagrafica speciale
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_clsgesans { get; set; }

    /// <summary>
    /// Nome DLL dialog per gestione/vis. campi speciali in doc.
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_dlldialdoc { get; set; }

    /// <summary>
    /// Nome classe dialog per gestione/vis. campi speciali in doc.
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_clsdialdoc { get; set; }

    /// <summary>
    /// Nome Tabella campi speciali
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_nomtabcs { get; set; }

    [InverseProperty("tabtipa")]
    public virtual ICollection<camtipa> camtipas { get; set; } = new List<camtipa>();
}
