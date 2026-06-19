using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe fattori moltiplicati (Y)  (CP3)
/// </summary>
[PrimaryKey("mdc_coddb", "mdc_riga", "mdc_progr", "mdc_codchip", "mdc_idchicond", "codditt")]
[Table("movdimoy")]
public partial class movdimoy
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdc_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_riga { get; set; }

    /// <summary>
    /// identificativo  singola condizione (0 se rk sotto movdis, cioè relativo a legama chiuso)
    /// </summary>
    [Key]
    public int mdc_progr { get; set; }

    /// <summary>
    /// Cod. chiave di percorso (categoria) interessata
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string mdc_codchip { get; set; } = null!;

    /// <summary>
    /// identificativo chiave di condizionamento (da chicond)
    /// </summary>
    [Key]
    public int mdc_idchicond { get; set; }

    /// <summary>
    /// Flag di richiamo per le chiavi di condiz.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mdc_flchicond { get; set; } = null!;

    /// <summary>
    /// Quota correttiva della quantità per la categoria
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_quotacor { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mdc_note { get; set; }
}
