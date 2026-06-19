using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Campoi selezionati tipo analisi (DWH)
/// </summary>
[PrimaryKey("ds_coddimd", "ds_coddwim", "ds_dataora", "codditt")]
[Table("dwselsto")]
public partial class dwselsto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. tipo analisi
    /// </summary>
    [Key]
    public short ds_coddwim { get; set; }

    /// <summary>
    /// n. progr. di campo (cioè della dim o del fact selezionato)
    /// </summary>
    [Key]
    public int ds_coddimd { get; set; }

    /// <summary>
    /// numero ordine click riga in grigia (per ordine campi select)
    /// </summary>
    public int ds_order { get; set; }

    /// <summary>
    /// valore del compo per le righe selezionate con scelta tra cod/descr ecc : blank=nulla C=solo codice D=descrizione E=cod+descr F=descr+cod
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ds_valcombo { get; set; } = null!;

    /// <summary>
    /// gruppo nella selezione delle dimensioni (1=cliente/fornitore, 2=prodotto 3= periodo 4=documento  5 facts, 6=altro, per ora...)
    /// </summary>
    public short ds_gruppo { get; set; }

    /// <summary>
    /// data ora (comrpeso i secondi) della memorizzazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime ds_dataora { get; set; }
}
