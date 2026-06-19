using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contatti (unifica le organizzazioni)
/// </summary>
[Table("contatti")]
public partial class contatti
{
    /// <summary>
    /// Progressivo contatto
    /// </summary>
    [Key]
    public int co_progr { get; set; }

    /// <summary>
    /// cognome/denominazione (se og_codcont = 0)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string co_descont { get; set; } = null!;

    /// <summary>
    /// nome(se og_codcont = 0)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? co_descont2 { get; set; }

    /// <summary>
    /// titolo (ing, ecc)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? co_titolo { get; set; }

    /// <summary>
    /// Indirizzo abitazione
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? co_indir { get; set; }

    /// <summary>
    /// cap abitazione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? co_cap { get; set; }

    /// <summary>
    /// Città, abitazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? co_citta { get; set; }

    /// <summary>
    /// Provincia, abitazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? co_prov { get; set; }

    /// <summary>
    /// Stato abitazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? co_stato { get; set; }

    /// <summary>
    /// Data di nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_datnasc { get; set; }

    /// <summary>
    /// sesso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_sesso { get; set; } = null!;

    /// <summary>
    /// Cod. operatore di Operat (solo 1 per ogni soggetto della ditta) corrispondente
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? co_coperat { get; set; }

    /// <summary>
    /// Nome utente account Facebook
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? co_fbuser { get; set; }

    /// <summary>
    /// Password account Facebook
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? co_fbpwd { get; set; }

    /// <summary>
    /// Nome utente account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? co_twitteruser { get; set; }

    /// <summary>
    /// Password account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? co_twitterpwd { get; set; }

    /// <summary>
    /// Nome utente account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? co_skypeuser { get; set; }

    /// <summary>
    /// Password account Twitter
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? co_skypepwd { get; set; }

    /// <summary>
    /// telefono Personale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? co_telefpers { get; set; }

    /// <summary>
    /// fax Personale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? co_faxpers { get; set; }

    /// <summary>
    /// ind. personale di posta el.
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? co_emailpers { get; set; }

    /// <summary>
    /// Cellulare Personale
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? co_cellpers { get; set; }

    /// <summary>
    /// Identificativo status commerciale
    /// </summary>
    public short co_codstco { get; set; }

    /// <summary>
    /// Progressivo contatto che ha presentato il contatto corrente
    /// </summary>
    public int co_referente { get; set; }
}
