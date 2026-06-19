using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Informazioni aggiuntive articoli gift card 
/// </summary>
[PrimaryKey("codditt", "ag_codart")]
[Table("articogift")]
public partial class articogift
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ag_codart { get; set; } = null!;

    /// <summary>
    /// Durata in gg della gift card
    /// </summary>
    public short ag_durata { get; set; }

    /// <summary>
    /// Data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ag_dtscad { get; set; }

    /// <summary>
    /// Valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ag_valore { get; set; }

    /// <summary>
    /// Carta Rimborsabile
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_rimbors { get; set; } = null!;

    /// <summary>
    /// Usabile a saldo (S) o anche parzialmente (N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ag_asaldo { get; set; } = null!;
}
