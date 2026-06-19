using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Zoom esclusione codici
/// </summary>
[PrimaryKey("es_nome", "es_ditta", "es_opnome", "es_ruolo", "es_escludi")]
[Table("eszoom")]
public partial class eszoom
{
    /// <summary>
    /// nome tabella zoom
    /// </summary>
    [Key]
    [StringLength(60)]
    [Unicode(false)]
    public string es_nome { get; set; } = null!;

    /// <summary>
    /// identificativo ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string es_ditta { get; set; } = null!;

    /// <summary>
    /// nome dell&apos;operatore (alternativo al ruolo)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string es_opnome { get; set; } = null!;

    /// <summary>
    /// ruolo operatore (alternativo al nome operatore)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string es_ruolo { get; set; } = null!;

    /// <summary>
    /// S = sono record da non visualizzare, N = devono essere visualizzati solo i recod indicati in
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string es_escludi { get; set; } = null!;

    /// <summary>
    /// codici da escludere, separati da ,: es 1, 2, 3, oppure, se stringhe, &apos;A&apos;, &apos;B&apos;, &apos;C&apos;, ...
    /// </summary>
    [Unicode(false)]
    public string es_cods { get; set; } = null!;
}
