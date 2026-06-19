using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Caselle della composizione (configuratore)
/// </summary>
[PrimaryKey("cca_codart", "cca_codconf", "cca_codinsi", "cca_codragg", "cca_codcase", "codditt")]
public partial class compca
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Riga progrssivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_riga { get; set; }

    /// <summary>
    /// Cod. articolo configurato
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cca_codart { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cca_codconf { get; set; } = null!;

    /// <summary>
    /// cod. insieme
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string cca_codinsi { get; set; } = null!;

    /// <summary>
    /// cod. raggruppamento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cca_codragg { get; set; } = null!;

    /// <summary>
    /// cod. casella
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string cca_codcase { get; set; } = null!;

    /// <summary>
    /// descr. della casella speciale
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? cca_descompcas { get; set; }

    /// <summary>
    /// prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cca_prezzo { get; set; }

    /// <summary>
    /// selezionata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_selez { get; set; } = null!;

    [ForeignKey("cca_codart, codditt")]
    [InverseProperty("compcas")]
    public virtual composiz composiz { get; set; } = null!;
}
