using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Unità locali associate alla ditta
/// </summary>
[PrimaryKey("codditt", "ul_coddest")]
[Table("anazul")]
public partial class anazul
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice indirizzo
    /// </summary>
    [Key]
    public int ul_coddest { get; set; }

    /// <summary>
    /// descrizione/denominazione 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ul_nomdest { get; set; }

    /// <summary>
    /// descrizione/denominazione 2
    /// </summary>
    [StringLength(128)]
    [Unicode(false)]
    public string? ul_nomdest2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? ul_inddest { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ul_capdest { get; set; }

    /// <summary>
    /// Localita&apos;/comune
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ul_locdest { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ul_prodest { get; set; }

    /// <summary>
    /// Turno di chiusura
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ul_turno { get; set; }

    /// <summary>
    /// Telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ul_telef { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? ul_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? ul_pariva { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ul_faxtlx { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ul_email { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ul_usaem { get; set; } = null!;

    /// <summary>
    /// stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ul_stato { get; set; }

    /// <summary>
    /// cod. comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? ul_codcomu { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? ul_codfisest { get; set; }

    /// <summary>
    /// stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ul_statofed { get; set; }

    /// <summary>
    /// luogo es. attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ul_esatt { get; set; } = null!;

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ul_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ul_longitud { get; set; }

    /// <summary>
    /// Colore specifico per destinazione ditta (per gestione multi-stabilimneit/sezionali)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string ul_colore { get; set; } = null!;

    /// <summary>
    /// Sezionale contabile in cui è compresa la destinazione
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string ul_codseco { get; set; } = null!;

    [ForeignKey("codditt")]
    [InverseProperty("anazuls")]
    public virtual tabanaz coddittNavigation { get; set; } = null!;
}
