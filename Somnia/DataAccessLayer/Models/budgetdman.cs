using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori mensili budget dettaglio
/// </summary>
[PrimaryKey("budm_tipork", "budm_escomp", "budm_commeca", "budm_codcena", "budm_codcfam", "budm_riga", "budm_rigaa", "budm_mese", "codditt")]
public partial class budgetdman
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
    public string budm_tipork { get; set; } = null!;

    /// <summary>
    /// Esercizio
    /// </summary>
    [Key]
    public short budm_escomp { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int budm_commeca { get; set; }

    /// <summary>
    /// Cod. Centro
    /// </summary>
    [Key]
    public short budm_codcena { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string budm_codcfam { get; set; } = null!;

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_riga { get; set; }

    /// <summary>
    /// Riga a
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_rigaa { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    [Key]
    public short budm_mese { get; set; }

    /// <summary>
    /// Valore preventivo costo iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal budm_valmesini { get; set; }

    /// <summary>
    /// Quantità preventivo  iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_qtamesini { get; set; }

    /// <summary>
    /// Valore preventivo costo revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal budm_valmesrev { get; set; }

    /// <summary>
    /// Quantità preventivo revisionato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_qtamesrev { get; set; }

    /// <summary>
    /// Valore Consuntivo Costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal budm_valmescon { get; set; }

    /// <summary>
    /// Quantità Consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_qtamescon { get; set; }
}
