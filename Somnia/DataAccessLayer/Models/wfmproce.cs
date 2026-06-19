using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modelli di Processo
/// </summary>
public partial class wfmproce
{
    /// <summary>
    /// Codice univoco del modello di processo
    /// </summary>
    [Key]
    public int mpr_idproces { get; set; }

    /// <summary>
    /// Nome del modello di processo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mpr_nome { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [Unicode(false)]
    public string? mpr_descr { get; set; }

    /// <summary>
    /// Data scadenza del modello di processo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mpr_datascad { get; set; }

    /// <summary>
    /// Determina se accetta task custom (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mpr_customtask { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mpr_note { get; set; }

    /// <summary>
    /// Stato del Processo (I=Incompleto, C=Completo/Pronto, U=In Uso, D=Dismesso)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mpr_stato { get; set; } = null!;

    /// <summary>
    /// Gruppo Responsabile di Processo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mpr_codgruppo { get; set; }

    /// <summary>
    /// Dettagli oggetto gestionale collegato
    /// </summary>
    [Unicode(false)]
    public string? mpr_dettogg { get; set; }
}
