using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Partecipanti alla Sessione Corso (SS)
/// </summary>
[PrimaryKey("codditt", "coo_codssco", "coo_datini", "coo_ogprogr")]
[Table("sscorsorga")]
public partial class sscorsorga
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Corso
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string coo_codssco { get; set; } = null!;

    /// <summary>
    /// data inizio corso
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime coo_datini { get; set; }

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione
    /// </summary>
    [Key]
    public int coo_ogprogr { get; set; }

    /// <summary>
    /// status : Partecipato,Superato,Non partecipato,Bocciato; default Iscritto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coo_status { get; set; } = null!;

    /// <summary>
    /// voto numerico
    /// </summary>
    public short? coo_voto { get; set; }

    /// <summary>
    /// flag impegno/ordine emesso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string coo_impemesso { get; set; } = null!;

    /// <summary>
    /// Rif Tipo ordine se coo_impemesso = S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? coo_imptipork { get; set; }

    /// <summary>
    /// Rif Anno ordine  se coo_impemesso = S
    /// </summary>
    public short? coo_impanno { get; set; }

    /// <summary>
    /// Rif Serie ordine se coo_impemesso = S
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? coo_impserie { get; set; }

    /// <summary>
    /// Rif Numero ordine se coo_impemesso = S
    /// </summary>
    public int? coo_impnumord { get; set; }

    /// <summary>
    /// data ora di iscrizione al corso (salvataggio sscorsorga)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime coo_dtoriscriz { get; set; }
}
