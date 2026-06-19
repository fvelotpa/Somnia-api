using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Esenzione CONAI per soggetto/tipo prodotto
/// </summary>
[PrimaryKey("codditt", "acn_conto", "acn_sotgru", "acn_dataini")]
[Table("anacona")]
public partial class anacona
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int acn_conto { get; set; }

    /// <summary>
    /// Codice Sottogruppo Merceologico
    /// </summary>
    [Key]
    public short acn_sotgru { get; set; }

    /// <summary>
    /// % esenz. conai
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acn_perescon { get; set; }

    /// <summary>
    /// Data inizio
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime acn_dataini { get; set; }

    /// <summary>
    /// Descrizione esenzione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? acn_descresenzione { get; set; }

    /// <summary>
    /// Data fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime acn_datafin { get; set; }
}
