using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella di definizione dei Campi Aggiuntivi dei Modelli per pratiche CCIAA
/// </summary>
[PrimaryKey("cca_coordy", "cca_coordx", "cca_prog")]
public partial class ccofldum
{
    /// <summary>
    /// Identificativo del Riquadro (Coordinata Y)
    /// </summary>
    [Key]
    public short cca_coordy { get; set; }

    /// <summary>
    /// Identificativo del Modello (Coordinata X)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cca_coordx { get; set; } = null!;

    /// <summary>
    /// Progressivo di ordinamento (parte da 0; -1 da non visualizzare)
    /// </summary>
    [Key]
    public short cca_prog { get; set; }

    /// <summary>
    /// Tipo del Campo (Label, Pulsante ecc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cca_type { get; set; }

    /// <summary>
    /// Label da assegnare al Campo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cca_label { get; set; }

    /// <summary>
    /// Posizione e caratteristiche del Controllo in cui si inputa il valore del Campo
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string? cca_posl { get; set; }
}
