using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe distinta base - TC abbinamenti colori
/// </summary>
[PrimaryKey("mdc_coddb", "mdc_riga", "mdc_rigaa", "codditt")]
[Table("movdistc")]
public partial class movdistc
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
    /// progressivo successivo
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_rigaa { get; set; }

    /// <summary>
    /// Codice ident. Variante colore padre
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string mdc_tccodvarp { get; set; } = null!;

    /// <summary>
    /// Codice ident. Variante colorefiglio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string mdc_tccodvarf { get; set; } = null!;
}
