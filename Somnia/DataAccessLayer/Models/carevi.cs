using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schema Budget CA, righe dettaglio
/// </summary>
[PrimaryKey("rev_codgrua", "rev_escompg", "rev_rev")]
public partial class carevi
{
    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    [Key]
    public short rev_codgrua { get; set; }

    /// <summary>
    /// Esercizio gruppo
    /// </summary>
    [Key]
    public short rev_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    [Key]
    public short rev_rev { get; set; }

    /// <summary>
    /// Data attivazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rev_datatt { get; set; }

    /// <summary>
    /// Data chiusura/congelamento  budget (non è più modificabile, se valorizzata )
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rev_datchiub { get; set; }

    /// <summary>
    /// Data chiusura/congelamento consuntivi (congelamento di priana2)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rev_datchiuc { get; set; }

    /// <summary>
    /// Status : &apos;A&apos; attiva, &apos;B&apos; aperta ma non attiva, C=congelato budget D=congelato budget e consuntivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rev_status { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? rev_note { get; set; }
}
