using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni caselle/chiavi
/// </summary>
[PrimaryKey("cc_codconf", "cc_codinsi", "cc_codragg", "cc_codcase", "cc_codchia", "cc_valchia", "codditt")]
public partial class caschium
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cc_codconf { get; set; } = null!;

    /// <summary>
    /// Cod. Insieme
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string cc_codinsi { get; set; } = null!;

    /// <summary>
    /// Cod. raggrupp.
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cc_codragg { get; set; } = null!;

    /// <summary>
    /// Cod. casella
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string cc_codcase { get; set; } = null!;

    /// <summary>
    /// Chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cc_codchia { get; set; } = null!;

    /// <summary>
    /// valore chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cc_valchia { get; set; } = null!;
}
