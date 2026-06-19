using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Altri indirizzi dell&apos;anag. generale
/// </summary>
[PrimaryKey("dd_codanag", "dd_coddest", "dd_datini")]
[Table("deststo")]
public partial class deststo
{
    /// <summary>
    /// Codice anagraf. generale
    /// </summary>
    [Key]
    public int dd_codanag { get; set; }

    /// <summary>
    /// Codice indirizzo
    /// </summary>
    [Key]
    public int dd_coddest { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime dd_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dd_datfin { get; set; }

    /// <summary>
    /// descrizione/denominazione 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dd_nomdest { get; set; }

    /// <summary>
    /// descrizione/denominazione 2
    /// </summary>
    [StringLength(128)]
    [Unicode(false)]
    public string? dd_nomdest2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? dd_inddest { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? dd_capdest { get; set; }

    /// <summary>
    /// Localita&apos;/comune
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dd_locdest { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? dd_prodest { get; set; }

    /// <summary>
    /// Turno di chiusura
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? dd_turno { get; set; }

    /// <summary>
    /// Telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? dd_telef { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? dd_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? dd_pariva { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? dd_faxtlx { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? dd_email { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_usaem { get; set; } = null!;

    /// <summary>
    /// stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dd_stato { get; set; }

    /// <summary>
    /// cod. comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? dd_codcomu { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? dd_codfisest { get; set; }

    /// <summary>
    /// stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? dd_statofed { get; set; }

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? dd_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? dd_longitud { get; set; }

    /// <summary>
    /// Soggetto NR : codice stato estero (x cod.ISO)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dd_estcodiso { get; set; }

    /// <summary>
    ///                      numero identificativo IVA stato estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? dd_estpariva { get; set; }

    [ForeignKey("dd_codanag, dd_coddest")]
    [InverseProperty("deststos")]
    public virtual destgen destgen { get; set; } = null!;
}
