using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati aggiuntivi righe fattura elettronica
/// </summary>
[PrimaryKey("codditt", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga", "mm_rigaa")]
[Table("movmagfe")]
public partial class movmagfe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mm_riga { get; set; }

    /// <summary>
    /// Riga matricola
    /// </summary>
    [Key]
    public short mm_rigaa { get; set; }

    /// <summary>
    /// Tipo dato aggiuntivo riga fattura elettronica
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string mm_tipodato { get; set; } = null!;

    /// <summary>
    /// testo riferito al tipo dato
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? mm_riferimtxt { get; set; }

    /// <summary>
    /// numero riferito al tipo dato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_riferimnum { get; set; }

    /// <summary>
    /// data riferita al tipo dato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_riferimdata { get; set; }
}
