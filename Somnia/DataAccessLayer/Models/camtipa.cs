using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Def. campi tipo articolo
/// </summary>
[PrimaryKey("ct_codtipa", "ct_ncampo", "codditt")]
[Table("camtipa")]
public partial class camtipa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabella tipo articolo
    /// </summary>
    [Key]
    public short ct_codtipa { get; set; }

    /// <summary>
    /// Indice del combo
    /// </summary>
    [Key]
    public short ct_ncampo { get; set; }

    /// <summary>
    /// Descr. campo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ct_descamp { get; set; }

    /// <summary>
    /// Tipo di campo (7=double, 8=data 10=stringa 20=combo 30 = tabella)
    /// </summary>
    public short ct_tipcamp { get; set; }

    /// <summary>
    /// Campo multiplo (es. attore in un articolo  film) N=no S=si P=multiplo precaricato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ct_multi { get; set; } = null!;

    /// <summary>
    /// cod. tipo variante
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? ct_codvari { get; set; }

    /// <summary>
    /// Link prodotto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ct_linkpr { get; set; } = null!;

    /// <summary>
    /// Link nuova ricerca (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ct_linkric { get; set; } = null!;

    /// <summary>
    /// gest. lingua (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ct_gestling { get; set; } = null!;

    /// <summary>
    /// Campo/attributo di ricerca (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ct_flcamporic { get; set; } = null!;

    /// <summary>
    /// il valore è un url (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ct_flurl { get; set; } = null!;

    [InverseProperty("camtipa")]
    public virtual ICollection<comtipa> comtipas { get; set; } = new List<comtipa>();

    [ForeignKey("ct_codtipa, codditt")]
    [InverseProperty("camtipas")]
    public virtual tabtipa tabtipa { get; set; } = null!;
}
