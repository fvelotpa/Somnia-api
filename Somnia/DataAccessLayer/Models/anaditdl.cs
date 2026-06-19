using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati luoghi conservazione scritture contabili
/// </summary>
[PrimaryKey("codditt", "dl_numprogr")]
[Table("anaditdl")]
public partial class anaditdl
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progressivo
    /// </summary>
    [Key]
    public short dl_numprogr { get; set; }

    /// <summary>
    /// Codice procedura   (0=tutte)                         [tabxxxx]   ???????
    /// </summary>
    public short? dl_codproc { get; set; }

    /// <summary>
    /// Tipo conservazione scritture : D=ditta/C=consulente/E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dl_fltipcon { get; set; } = null!;

    /// <summary>
    /// Se presso la ditta      : numero progressivo sede anagrafica
    /// </summary>
    public short? dl_dtprosede { get; set; }

    /// <summary>
    /// Se presso consulente : num.progressivo anagrafica generale
    /// </summary>
    public int? dl_coproana { get; set; }

    /// <summary>
    ///                                   num.progressivo sede anagrafica consulente
    /// </summary>
    public short? dl_coprosede { get; set; }

    /// <summary>
    ///                     oppure    descrizione manuale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dl_codesman { get; set; }

    /// <summary>
    /// Conservate in parte ?   (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dl_flconspar { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dl_dtinival { get; set; }

    /// <summary>
    /// Data fine   validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dl_dtfinval { get; set; }
}
