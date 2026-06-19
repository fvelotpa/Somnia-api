using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie cespiti , dati per ditta
/// </summary>
[PrimaryKey("codditt", "tb_codcace")]
[Table("tabcacd")]
public partial class tabcacd
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cat. cespiti
    /// </summary>
    [Key]
    public short tb_codcace { get; set; }

    /// <summary>
    /// % abbattimento (max 50%) (-1 nessun abbattimento) (0=quello indicato al momento dell&apos;elab.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percabb { get; set; }

    /// <summary>
    /// Data inizio affitto azienda
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtinafaz { get; set; }

    /// <summary>
    /// Data fine affitto azienda
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtfiafaz { get; set; }
}
