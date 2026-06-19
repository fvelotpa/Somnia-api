using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "cf_codcamp", "cf_progr")]
[Table("campfdb")]
public partial class campfdb
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Campagna
    /// </summary>
    [Key]
    public short cf_codcamp { get; set; }

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int cf_progr { get; set; }

    /// <summary>
    /// Status (A:attivo, N=annullato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cf_status { get; set; } = null!;

    /// <summary>
    /// Motivazione di stato
    /// </summary>
    public int cf_codmsta { get; set; }

    /// <summary>
    /// Tipo risposta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cf_tiporisp { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string cf_descr { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? cf_note { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int cf_codlead { get; set; }

    /// <summary>
    /// Codice opportunità
    /// </summary>
    public int cf_codoppo { get; set; }

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    public int cf_codobi { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cf_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cf_opnome { get; set; }

    /// <summary>
    /// Creato nuovo lead
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cf_nuovolead { get; set; } = null!;

    /// <summary>
    /// Creata nuova opportunità
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cf_nuovoopp { get; set; } = null!;

    /// <summary>
    /// Creata nuovo obiettivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cf_nuovoobi { get; set; } = null!;
}
