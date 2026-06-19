using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Istanze di Task
/// </summary>
[Table("wfitask")]
public partial class wfitask
{
    /// <summary>
    /// Identificativo univoco dell&apos;istanza di task
    /// </summary>
    [Key]
    public int ita_idtask { get; set; }

    /// <summary>
    /// Identificativo del modello di task associato all&apos;istanza
    /// </summary>
    public int ita_idmtask { get; set; }

    /// <summary>
    /// Identificativo dell&apos;istanza di processo associata all&apos;istanza di task
    /// </summary>
    public int ita_idiproces { get; set; }

    /// <summary>
    /// Data di creazione dell&apos;istanza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ita_datacreaz { get; set; }

    /// <summary>
    /// Data prevista per la chiusura del task
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ita_dataprevchius { get; set; }

    /// <summary>
    /// Data di chiusura del task
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ita_datachius { get; set; }

    /// <summary>
    /// Utente che apre l&apos;istanza di task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ita_userapertura { get; set; }

    /// <summary>
    /// Utente che chiude l&apos;istanza di task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ita_userchiusura { get; set; }

    /// <summary>
    /// Utente assegnato al Task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ita_userassegnato { get; set; }

    /// <summary>
    /// Codice del gruppo di lavoro WorkFlow
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ita_codgruppo { get; set; }

    /// <summary>
    /// Stato del task (&apos;A&apos; = Aperto, &apos;C&apos; = Completo, &apos;X&apos; = Annullato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ita_stato { get; set; } = null!;

    /// <summary>
    /// Note Utente
    /// </summary>
    [Unicode(false)]
    public string ita_note { get; set; } = null!;

    /// <summary>
    /// Note Chiusura
    /// </summary>
    [Unicode(false)]
    public string ita_notec { get; set; } = null!;

    /// <summary>
    /// Coordinata X (LEFT) del nodo
    /// </summary>
    public int ita_coordx { get; set; }

    /// <summary>
    /// Coordinata Y (TOP) del nodo
    /// </summary>
    public int ita_coordy { get; set; }

    /// <summary>
    /// Percentuale della dimensione del nodo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ita_sizeperc { get; set; }

    /// <summary>
    /// Data inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ita_dataini { get; set; }

    /// <summary>
    /// Ora inizio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ita_oraini { get; set; }

    /// <summary>
    /// Data fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ita_datafin { get; set; }

    /// <summary>
    /// Ora fine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ita_orafin { get; set; }
}
