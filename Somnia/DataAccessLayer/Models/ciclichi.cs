using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi config. /Cicli di lavorazione
/// </summary>
[PrimaryKey("ddc_coddb", "ddc_riga", "ddc_codchia", "ddc_valchia", "codditt")]
[Table("ciclichi")]
public partial class ciclichi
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
    public string ddc_coddb { get; set; } = null!;

    /// <summary>
    /// progr. riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ddc_riga { get; set; }

    /// <summary>
    /// cod. chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string ddc_codchia { get; set; } = null!;

    /// <summary>
    /// valore chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string ddc_valchia { get; set; } = null!;
}
