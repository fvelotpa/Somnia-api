using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qan_progr", "codditt")]
[Table("nqanamatr")]
public partial class nqanamatr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo anagrafica licenziatario (nella migrazione è l&apos;attuale n. matricola) (per le nuove un contatore a parte)
    /// </summary>
    [Key]
    public int qan_progr { get; set; }

    /// <summary>
    /// denominazione utente finale
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string qan_nomlic { get; set; } = null!;

    /// <summary>
    /// indirizzo
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? qan_indirlic { get; set; }

    /// <summary>
    /// città
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? qan_cittalic { get; set; }

    /// <summary>
    /// provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? qan_provlic { get; set; }

    /// <summary>
    /// cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? qan_caplic { get; set; }

    /// <summary>
    /// regione geografica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? qan_regione { get; set; }

    /// <summary>
    /// stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? qan_stato { get; set; }

    /// <summary>
    /// partita iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string qan_parivalic { get; set; } = null!;

    /// <summary>
    /// legale rappr.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? qan_legrapp { get; set; }

    /// <summary>
    /// telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? qan_telef { get; set; }

    /// <summary>
    /// fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? qan_fax { get; set; }

    /// <summary>
    /// e-mail
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? qan_email { get; set; }

    /// <summary>
    /// referente (persona)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? qan_referen { get; set; }

    /// <summary>
    /// Codice settore attività utente (da TABNQSA)
    /// </summary>
    public int qan_codnqsa { get; set; }

    /// <summary>
    /// descr attività utente
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? qan_desattut { get; set; }

    /// <summary>
    /// Sistema Operativo
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? qan_sistop { get; set; }

    /// <summary>
    /// Tipo Database
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? qan_tipodb { get; set; }

    /// <summary>
    /// Software precedente (convertito)
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? qan_softpre { get; set; }
}
