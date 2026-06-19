using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella di definizione dei Campi dei Modelli per pratiche CCIAA
/// </summary>
[PrimaryKey("ccf_coordy", "ccf_coordx", "ccf_prog")]
[Table("ccofld")]
public partial class ccofld
{
    /// <summary>
    /// Identificativo del Riquadro (Coordinata Y)
    /// </summary>
    [Key]
    public short ccf_coordy { get; set; }

    /// <summary>
    /// Identificativo del Modello (Coordinata X)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ccf_coordx { get; set; } = null!;

    /// <summary>
    /// Progressivo di ordinamento (parte da 0; -1 da non visualizzare)
    /// </summary>
    [Key]
    public short ccf_prog { get; set; }

    /// <summary>
    /// Identificativo del Campo (Coordinata Z)
    /// </summary>
    public short ccf_coordz { get; set; }

    /// <summary>
    /// Tag del Campo (per Telematico ?)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ccf_tag { get; set; }

    /// <summary>
    /// Lunghezza del Campo in byte (per tracciato record)
    /// </summary>
    public short ccf_len { get; set; }

    /// <summary>
    /// Tipo del Campo (Numerico, CheckBox, OptionBox ecc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ccf_type { get; set; }

    /// <summary>
    /// Campo Multilinea oppure Griglia (&quot;0&quot; = No; &quot;S&quot; = Si; &quot;G&quot; = Inizio Griglia; &quot;H&quot; = Fine Griglia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ccf_multi { get; set; }

    /// <summary>
    /// Nome della eventuale tabella (e del campo di query) che contiene tutti i possibili valori che può assumere il Campo
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string? ccf_dati { get; set; }

    /// <summary>
    /// Label da assegnare al Campo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ccf_label { get; set; }

    /// <summary>
    /// Posizione e caratteristiche della Label del Campo
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string? ccf_posl { get; set; }

    /// <summary>
    /// Posizione e caratteristiche del Controllo in cui si inputa il valore del Campo
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string? ccf_posc { get; set; }

    /// <summary>
    /// Flag per campo obbligatorio (0 = No; O Si)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ccf_obl { get; set; }
}
