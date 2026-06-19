using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ef_idelab")]
[Table("eftestate")]
public partial class eftestate
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// N° elaborazione
    /// </summary>
    [Key]
    public int ef_idelab { get; set; }

    /// <summary>
    /// Data creazione elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ef_dataelab { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ef_descriz { get; set; }

    /// <summary>
    /// Anno di riferimento
    /// </summary>
    public short ef_anno { get; set; }

    /// <summary>
    /// Data creazione elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ef_datini { get; set; }

    /// <summary>
    /// Data creazione elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ef_datfin { get; set; }

    /// <summary>
    /// Variazione trasmessa (N/S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ef_prodef { get; set; } = null!;

    /// <summary>
    /// Numero fatture da inserire in ogni file xml
    /// </summary>
    public int ef_nrigheperfile { get; set; }

    /// <summary>
    /// Versione semplificata (senza gestire i campi che sono stati resi facoltativi dal secondo semestre del 2017) (s = semplificata, C = completa)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ef_semp { get; set; } = null!;

    /// <summary>
    /// Versione tracciato
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ef_verstracciato { get; set; } = null!;
}
