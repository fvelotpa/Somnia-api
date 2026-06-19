using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizzazione Retail
/// </summary>
[PrimaryKey("codditt", "re_codruaz", "re_codrere", "re_campo", "re_indice")]
[Index("re_tipo", "re_codruaz", "codditt", Name = "repers_key1")]
public partial class reper
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice ruolo aziendale
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string re_codruaz { get; set; } = null!;

    /// <summary>
    /// Codice reparto
    /// </summary>
    [Key]
    public int re_codrere { get; set; }

    /// <summary>
    /// Nome campo dell&apos;interfaccia
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string re_campo { get; set; } = null!;

    /// <summary>
    /// Indice di re_campo se può assumere più valori
    /// </summary>
    [Key]
    public short re_indice { get; set; }

    /// <summary>
    /// Raggruppamento logico di re_campo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string re_tipo { get; set; } = null!;

    /// <summary>
    /// Valore di tipo stringa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? re_valstr { get; set; }

    /// <summary>
    /// Valore di tipo numerico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal re_valnum { get; set; }

    /// <summary>
    /// Valore di tipo data/ora
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? re_valdtor { get; set; }
}
