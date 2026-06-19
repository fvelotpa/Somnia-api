using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Premio
/// </summary>
[PrimaryKey("codditt", "pr_codrecp", "pr_codpre")]
[Table("removcp")]
public partial class removcp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice catalogo Premi
    /// </summary>
    [Key]
    public int pr_codrecp { get; set; }

    /// <summary>
    /// Codice Premio
    /// </summary>
    [Key]
    public int pr_codpre { get; set; }

    /// <summary>
    /// Descrizione Premio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pr_despre { get; set; }

    /// <summary>
    /// Numero punti richiesto
    /// </summary>
    public int pr_ptiric { get; set; }

    /// <summary>
    /// Valore richiesto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pr_valric { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? pr_note { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pr_codart { get; set; }

    /// <summary>
    /// Quantità articolo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pr_artqta { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public int pr_codrepr { get; set; }

    /// <summary>
    /// Quantità massima di premi (premio descrittivo / articolo / promozione) assegnabili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pr_qtamax { get; set; }

    /// <summary>
    /// Premio : S = non assegnabile ; N= assegnabile
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pr_bloccato { get; set; } = null!;

    /// <summary>
    /// Numero giorni massimo per consumo premio (solo se promozione)
    /// </summary>
    public int pr_ggmaxcons { get; set; }
}
