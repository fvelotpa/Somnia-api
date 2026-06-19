using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Corpo regole e-mail
/// </summary>
[PrimaryKey("re_codreem", "re_riga")]
[Table("movreem")]
public partial class movreem
{
    /// <summary>
    /// Codice regola
    /// </summary>
    [Key]
    public short re_codreem { get; set; }

    /// <summary>
    /// Riga regola
    /// </summary>
    [Key]
    public short re_riga { get; set; }

    /// <summary>
    /// Tipo di rig, (se Condizione, Azione, Eccezione (predisposto per le eccezioni, da vedere se gestirlo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? re_tipork { get; set; }

    /// <summary>
    /// Codice della condizione\azione da applicare
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string re_codice { get; set; } = null!;

    /// <summary>
    /// Valore 1 da applicare alla condizione\azione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string re_valore1 { get; set; } = null!;

    /// <summary>
    /// Valore 2 da applicare alla condizione\azione (se richiesto dalla condizione\azione)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string re_valore2 { get; set; } = null!;

    /// <summary>
    /// Valore 3 da applicare alla condizione\azione (se richiesto dalla condizione\azione)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string re_valore3 { get; set; } = null!;

    /// <summary>
    /// Valore 4 da applicare alla condizione\azione (se richiesto dalla condizione\azione)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string re_valore4 { get; set; } = null!;

    /// <summary>
    /// Valore 5 da applicare alla condizione\azione (se richiesto dalla condizione\azione)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string re_valore5 { get; set; } = null!;
}
