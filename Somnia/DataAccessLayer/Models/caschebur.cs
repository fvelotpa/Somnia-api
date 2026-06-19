using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schema Budget CA, righe per regole ribalt.(ex HH_MODCOSTIDEST)
/// </summary>
[PrimaryKey("pbr_codgrua", "pbr_tipork", "pbr_coddica", "pbr_codtcdc", "pbr_escompg", "pbr_rev", "pbr_riga", "pbr_coddriv")]
[Table("caschebur")]
[Index("pbr_riga", Name = "caschebur_keyec")]
public partial class caschebur
{
    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    [Key]
    public short pbr_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pbr_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregazione budget (tabdica)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pbr_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo o commessa, ecc del modello/schema , destinataria dei costi (cioè che contiene i costi s caricati)
    /// </summary>
    [Key]
    public short pbr_codtcdc { get; set; }

    /// <summary>
    /// Esercizio gruppo
    /// </summary>
    [Key]
    public short pbr_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    [Key]
    public short pbr_rev { get; set; }

    /// <summary>
    /// Riga  (riga del schema budget che contiene i costi scaricati )
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pbr_riga { get; set; }

    /// <summary>
    /// cod. driver utilizzato per il ribaltamento (driver usatoper lo scarico dei costi)
    /// </summary>
    [Key]
    [StringLength(9)]
    [Unicode(false)]
    public string pbr_coddriv { get; set; } = null!;
}
