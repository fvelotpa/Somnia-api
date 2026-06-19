using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "opa_codoppo", "opa_progr")]
[Table("oppart")]
public partial class oppart
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) opportunità
    /// </summary>
    [Key]
    public int opa_codoppo { get; set; }

    /// <summary>
    /// Progressivo di riga
    /// </summary>
    [Key]
    public int opa_progr { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string opa_codart { get; set; } = null!;

    /// <summary>
    /// unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? opa_unmis { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal opa_quant { get; set; }

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal opa_prezzo { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? opa_note { get; set; }

    /// <summary>
    /// Valore  della riga ordine (qta * prz / perqta - sconti )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal opa_valore { get; set; }
}
