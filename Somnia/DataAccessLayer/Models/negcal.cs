using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Calendario aperture negozi
/// </summary>
[PrimaryKey("codditt", "nc_codstab", "nc_data")]
[Table("negcal")]
public partial class negcal
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento
    /// </summary>
    [Key]
    public int nc_codstab { get; set; }

    /// <summary>
    /// Data
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime nc_data { get; set; }

    /// <summary>
    /// Ora apertura negozio mattino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_oraap1 { get; set; }

    /// <summary>
    /// Ora chiusura negozio mattino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_orach1 { get; set; }

    /// <summary>
    /// Ora apertura negozio pomeriggio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_oraap2 { get; set; }

    /// <summary>
    /// Ora chiusura negozio pomeriggio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nc_orach2 { get; set; }

    /// <summary>
    /// Stato negozio (A=aperto, C=chiuso,..)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nc_stato { get; set; } = null!;
}
