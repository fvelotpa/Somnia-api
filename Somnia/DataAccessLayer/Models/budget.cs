using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Budget
/// </summary>
[PrimaryKey("bu_tipork", "bu_escomp", "bu_commeca", "bu_codcena", "bu_codcfam", "bu_riga", "codditt")]
[Table("budget")]
public partial class budget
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
    public string bu_tipork { get; set; } = null!;

    /// <summary>
    /// Esercizio
    /// </summary>
    [Key]
    public short bu_escomp { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int bu_commeca { get; set; }

    /// <summary>
    /// Cod. Centro
    /// </summary>
    [Key]
    public short bu_codcena { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string bu_codcfam { get; set; } = null!;

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_riga { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string bu_subcommeca { get; set; } = null!;

    /// <summary>
    /// Conto
    /// </summary>
    public int bu_conto { get; set; }

    /// <summary>
    /// Origine C=CG, M=mag O=Ore manod. L=lavcent
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? bu_origine { get; set; }

    /// <summary>
    /// Dare/avere (=costo/ricavo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_darave { get; set; } = null!;

    /// <summary>
    /// Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? bu_unmis { get; set; }

    /// <summary>
    /// Valore preventivo costo iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_valannini { get; set; }

    /// <summary>
    /// Valore preventivo ricavo iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_vallistini { get; set; }

    /// <summary>
    /// Quantità preventivo iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtaannini { get; set; }

    /// <summary>
    /// Valore preventivo costo revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_valannrev { get; set; }

    /// <summary>
    /// Valore preventivo ricavo revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_vallistrev { get; set; }

    /// <summary>
    /// Quantità preventivo revisionato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtaannrev { get; set; }

    /// <summary>
    /// Valore Consuntivo costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_valanncon { get; set; }

    /// <summary>
    /// Valore Consuntivo ricavo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_vallistcon { get; set; }

    /// <summary>
    /// Quantità consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtaanncon { get; set; }

    /// <summary>
    /// Da ribaltare (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_ribalt { get; set; } = null!;

    /// <summary>
    /// Solo ribaltamento (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_solorib { get; set; } = null!;

    /// <summary>
    /// Note riga commessa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bu_note { get; set; }

    /// <summary>
    /// costo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal bu_costoun { get; set; }

    /// <summary>
    /// prezzo unitario (solo comm)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal bu_przun { get; set; }
}
