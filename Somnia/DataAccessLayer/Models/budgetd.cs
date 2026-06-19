using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Budget dettagli
/// </summary>
[PrimaryKey("bud_tipork", "bud_escomp", "bud_commeca", "bud_codcena", "bud_codcfam", "bud_riga", "bud_rigaa", "codditt")]
[Table("budgetd")]
public partial class budgetd
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string bud_tipork { get; set; } = null!;

    /// <summary>
    /// Esercizio
    /// </summary>
    [Key]
    public short bud_escomp { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int bud_commeca { get; set; }

    /// <summary>
    /// Cod. Centro
    /// </summary>
    [Key]
    public short bud_codcena { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string bud_codcfam { get; set; } = null!;

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_riga { get; set; }

    /// <summary>
    /// Riga a
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_rigaa { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? bud_codart { get; set; }

    /// <summary>
    /// Descrizione articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bud_desart { get; set; }

    /// <summary>
    /// Cod. lavorazione
    /// </summary>
    public short? bud_codlavo { get; set; }

    /// <summary>
    /// Descriz. lavorazione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? bud_deslavo { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? bud_unmis { get; set; }

    /// <summary>
    /// Valore preventivo costo iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bud_valannini { get; set; }

    /// <summary>
    /// Valore preventivo ricavo iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bud_vallistini { get; set; }

    /// <summary>
    /// Quantità preventivo  iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_qtaannini { get; set; }

    /// <summary>
    /// Valore preventivo costo revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bud_valannrev { get; set; }

    /// <summary>
    /// Valore preventivo ricavo revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bud_vallistrev { get; set; }

    /// <summary>
    /// Quantità preventivo revisionato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_qtaannrev { get; set; }

    /// <summary>
    /// Valore Consuntivo costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bud_valanncon { get; set; }

    /// <summary>
    /// Valore consuntivo ricavo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bud_vallistcon { get; set; }

    /// <summary>
    /// Quantità Consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bud_qtaanncon { get; set; }
}
