using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Istanze di processo
/// </summary>
public partial class wfiproce
{
    /// <summary>
    /// Identificatore dell&apos;istanza di un processo
    /// </summary>
    [Key]
    public int ipr_idproces { get; set; }

    /// <summary>
    /// Identificatore del modello di processo associato all&apos;istanza
    /// </summary>
    public int ipr_idmproces { get; set; }

    /// <summary>
    /// Data di creazione dell&apos;istanza di processo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ipr_datacreaz { get; set; }

    /// <summary>
    /// Data di chiususa dell&apos;istanza di processo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ipr_datachius { get; set; }

    /// <summary>
    /// Utente che apre l&apos;istanza di Processo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ipr_userapertura { get; set; }

    /// <summary>
    /// Utente che chiude l&apos;istanza di Processo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ipr_userchiusura { get; set; }

    /// <summary>
    /// Stato dell&apos;istanza di processo (&apos;A&apos; = Attivo, &apos;C&apos; = Completato, &apos;X&apos; = Annullato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ipr_stato { get; set; } = null!;

    /// <summary>
    /// Identificativo dell&apos;oggetto gestionale associato all&apos;istanza
    /// </summary>
    public int ipr_idlink { get; set; }

    /// <summary>
    /// Regola di attivazione che ha generato l&apos;istanza di processo
    /// </summary>
    public int ipr_idregatt { get; set; }

    /// <summary>
    /// Dettaglio oggetto gestionale collegato
    /// </summary>
    [Unicode(false)]
    public string? ipr_dettogg { get; set; }

    /// <summary>
    /// Note processo
    /// </summary>
    [Unicode(false)]
    public string? ipr_note { get; set; }

    /// <summary>
    /// Data scadenza 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ipr_datascad1 { get; set; }

    /// <summary>
    /// Data scadenza 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ipr_datascad2 { get; set; }
}
