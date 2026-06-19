using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Default testo mail per invii automatici
/// </summary>
[PrimaryKey("em_tipo", "em_tipork", "em_serie", "em_codling", "em_opnome", "em_modellidoc")]
[Table("emaildef")]
public partial class emaildef
{
    /// <summary>
    /// Tipo invio P = PDF, W = Word
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string em_tipo { get; set; } = null!;

    /// <summary>
    /// Tipo documento (testmag.tm_tipork, testord.td_tipork, testoff.td_tipork)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string em_tipork { get; set; } = null!;

    /// <summary>
    /// Serie documento / ordine / offerta
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string em_serie { get; set; } = null!;

    /// <summary>
    /// Ruolo aziendale (tabruaz) a cui inviare
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string em_codruaz { get; set; } = null!;

    /// <summary>
    /// Oggetto e-mail
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_oggetto { get; set; }

    /// <summary>
    /// Testo e-mail
    /// </summary>
    [Unicode(false)]
    public string? em_testo { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public int em_codling { get; set; }

    /// <summary>
    /// Operatore
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string em_opnome { get; set; } = null!;

    /// <summary>
    /// Mittente preferenziale
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_email { get; set; }

    /// <summary>
    /// Modelli doc
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string em_modellidoc { get; set; } = null!;
}
