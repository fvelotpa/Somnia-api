using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi analisi (DWH, impostazioni)
/// </summary>
[PrimaryKey("tb_coddwim", "codditt")]
[Table("tabdwim")]
public partial class tabdwim
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo analisi (datawarehouse impostazioni)
    /// </summary>
    [Key]
    public short tb_coddwim { get; set; }

    /// <summary>
    /// Descrizione tipo analisi
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_desdwim { get; set; } = null!;

    /// <summary>
    /// cod. scenario (per ora 1= vendite/acquisti/ordini/impegni)
    /// </summary>
    public short tb_dwscenario { get; set; }

    /// <summary>
    /// OBS tipo analisi  : ACQ acquisti/ord forn VEN=vendite/imp. clienti  SCP=scarichi prod =consumi/imp.prod.  CRP=carichi produizione/ord. prod  : sotto:facts
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_dwtipo { get; set; } = null!;

    /// <summary>
    /// Con campi calcolati ? S/N (se S gestisce query group by e griglia dati originali)(PER ORA NON USATO)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_camcalc { get; set; } = null!;

    /// <summary>
    /// estrai solo facts selezionati S/N (per la sicurezza)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_solofsel { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? tb_dwimnote { get; set; }

    /// <summary>
    /// elaborazione multiditta S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_multid { get; set; } = null!;

    /// <summary>
    /// select/where modificata dall&apos;utente (ev.)
    /// </summary>
    [Unicode(false)]
    public string? tb_selwherem { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tb_impostagente { get; set; }

    public short? tb_agente { get; set; }

    /// <summary>
    /// Includere periodi senza movimenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_periodi { get; set; } = null!;
}
