using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (testate) (SU)
/// </summary>
[Table("supostt")]
[Index("spt_postid", Name = "supostt_sur_relid")]
public partial class supostt
{
    /// <summary>
    /// ditta corrente al momento del post
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id post  (globale del database azienda)
    /// </summary>
    [Key]
    public int spt_postid { get; set; }

    /// <summary>
    /// Operatore che ha creato il post
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string spt_opnome { get; set; } = null!;

    /// <summary>
    /// data e ora creazione della pubblicazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spt_dtorpost { get; set; }

    /// <summary>
    /// testo del post (rtf)
    /// </summary>
    [Unicode(false)]
    public string? spt_testo { get; set; }

    /// <summary>
    /// Può fare commenti Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_cancomm { get; set; } = null!;

    /// <summary>
    /// Può dire mi piace Si, No, solo Interni, solo Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_canilike { get; set; } = null!;

    /// <summary>
    /// Oggetto modificabile Si, No, I=Solo interni ,E=solo esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_canmodi { get; set; } = null!;

    /// <summary>
    /// data e ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spt_ultagg { get; set; }

    /// <summary>
    /// Oggetto modificabile Si, No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spt_nts { get; set; } = null!;
}
