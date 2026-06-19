using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori mensili Budget
/// </summary>
[PrimaryKey("bum_tipork", "bum_escomp", "bum_commeca", "bum_codcena", "bum_codcfam", "bum_riga", "bum_mese", "codditt")]
public partial class budgetman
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
    public string bum_tipork { get; set; } = null!;

    /// <summary>
    /// Esercizio
    /// </summary>
    [Key]
    public short bum_escomp { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int bum_commeca { get; set; }

    /// <summary>
    /// Cod. Centro
    /// </summary>
    [Key]
    public short bum_codcena { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string bum_codcfam { get; set; } = null!;

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_riga { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    [Key]
    public short bum_mese { get; set; }

    /// <summary>
    /// Valore Preventivo Costo Iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bum_valmesini { get; set; }

    /// <summary>
    /// Quantità Preventivo iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_qtamesini { get; set; }

    /// <summary>
    /// Valore Preventivo Costo Revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bum_valmesrev { get; set; }

    /// <summary>
    /// Quantità Preventivo Revisionato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_qtamesrev { get; set; }

    /// <summary>
    /// Valore Consuntivo Costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bum_valmescon { get; set; }

    /// <summary>
    /// Quantità Consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_qtamescon { get; set; }
}
