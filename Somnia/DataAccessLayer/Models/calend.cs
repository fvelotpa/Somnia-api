using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Eccezioni Calendario operativo
/// </summary>
[PrimaryKey("ca_codcal", "ca_mese", "ca_giorno", "ca_anno", "codditt")]
[Table("calend")]
public partial class calend
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice calendario
    /// </summary>
    [Key]
    public short ca_codcal { get; set; }

    /// <summary>
    /// Mese in oggetto
    /// </summary>
    [Key]
    public short ca_mese { get; set; }

    /// <summary>
    /// Giorno in oggetto
    /// </summary>
    [Key]
    public short ca_giorno { get; set; }

    /// <summary>
    /// Anno in esame
    /// </summary>
    [Key]
    public short ca_anno { get; set; }

    /// <summary>
    /// Ora di inizio 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orainizm1 { get; set; }

    /// <summary>
    /// Ora di fine 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orafinm1 { get; set; }

    /// <summary>
    /// Ora di inizio 1°  turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orainizp1 { get; set; }

    /// <summary>
    /// Ora di fine 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orafinp1 { get; set; }

    /// <summary>
    /// Ora di inizio 2°  turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orainizm2 { get; set; }

    /// <summary>
    /// Ora di fine 2° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orafinm2 { get; set; }

    /// <summary>
    /// Ora di inizio 2°  turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orainizp2 { get; set; }

    /// <summary>
    /// Ora di fine 2° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orafinp2 { get; set; }

    /// <summary>
    /// Ora di inizio 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orainizm3 { get; set; }

    /// <summary>
    /// Ora di fine 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orafinm3 { get; set; }

    /// <summary>
    /// Ora di inizio3°  turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orainizp3 { get; set; }

    /// <summary>
    /// Ora di fine 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_orafinp3 { get; set; }

    /// <summary>
    /// Tipo di giorno Lavorativo = &quot;L&quot; o Festivo = &quot;F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_tipogio { get; set; } = null!;
}
