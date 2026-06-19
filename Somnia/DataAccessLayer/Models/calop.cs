using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Calendario (base e derivati)
/// </summary>
[PrimaryKey("tb_codcal", "tb_anno", "codditt")]
[Table("calop")]
public partial class calop
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice calendario
    /// </summary>
    [Key]
    public short tb_codcal { get; set; }

    /// <summary>
    /// Anno in esame
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descal { get; set; }

    /// <summary>
    /// Calendario standard collegato (0 nessuno)
    /// </summary>
    public short tb_calstdcoll { get; set; }

    /// <summary>
    /// Calendario di base S o N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_calbase { get; set; } = null!;

    /// <summary>
    /// Ora iniziale al mattino 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizm1 { get; set; }

    /// <summary>
    /// Ora finale al mattino 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinm1 { get; set; }

    /// <summary>
    /// Ora iniziale al pomeriggio 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizp1 { get; set; }

    /// <summary>
    /// Ora finale al pomeriggio 1° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinp1 { get; set; }

    /// <summary>
    /// Ora iniziale al mattino 2° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizm2 { get; set; }

    /// <summary>
    /// Ora finale al mattino 2° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinm2 { get; set; }

    /// <summary>
    /// Ora iniziale al pomeriggio 2° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizp2 { get; set; }

    /// <summary>
    /// Ora finale al pomeriggio 2° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinp2 { get; set; }

    /// <summary>
    /// Ora iniziale al mattino 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizm3 { get; set; }

    /// <summary>
    /// Ora finale al mattino 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinm3 { get; set; }

    /// <summary>
    /// Ora iniziale al pomeriggio 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orainizp3 { get; set; }

    /// <summary>
    /// Ora finale al pomeriggio 3° turno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orafinp3 { get; set; }

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno1 { get; set; } = null!;

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno2 { get; set; } = null!;

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno3 { get; set; } = null!;

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno4 { get; set; } = null!;

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno5 { get; set; } = null!;

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno6 { get; set; } = null!;

    /// <summary>
    /// Lavorativo &quot;L&quot; o F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giorno7 { get; set; } = null!;
}
