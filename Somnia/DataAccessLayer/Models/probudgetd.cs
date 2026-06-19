using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe Schemi Budget
/// </summary>
[PrimaryKey("pbd_tipork", "pbd_riga", "pbd_rigaa", "codditt")]
[Table("probudgetd")]
public partial class probudgetd
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pbd_tipork { get; set; } = null!;

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pbd_riga { get; set; }

    /// <summary>
    /// Riga a
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pbd_rigaa { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pbd_codart { get; set; }

    /// <summary>
    /// Descrizione Articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? pbd_desart { get; set; }

    /// <summary>
    /// Cod. Lavorazione
    /// </summary>
    public short? pbd_codlavo { get; set; }

    /// <summary>
    /// Descr. Lavorazione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? pbd_deslavo { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pbd_unmis { get; set; }
}
