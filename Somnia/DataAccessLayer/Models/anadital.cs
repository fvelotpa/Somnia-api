using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : elenco luoghi aggiuntivi
/// </summary>
[PrimaryKey("codditt", "al_coddest")]
[Table("anadital")]
public partial class anadital
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progressivo sede (progr=destgen)                  #
    /// </summary>
    [Key]
    public short al_coddest { get; set; }

    /// <summary>
    /// Codice tipo fiscale sede (tipo sede per mod.AA7/AA9 - 0=non interessato)  # [tabdsed]
    /// </summary>
    public short? al_codtpse { get; set; }

    /// <summary>
    /// Camera Commercio:descrizione CCIAA                       #
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string al_cciaades { get; set; } = null!;

    /// <summary>
    ///                               codice   provincia                        #  [tabprov]
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string al_cciaaprov { get; set; } = null!;

    /// <summary>
    ///                               numero REA  sede                      #
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string al_cciaanum { get; set; } = null!;

    /// <summary>
    ///                               data      iscrizione                       #
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? al_cciaadata { get; set; }

    /// <summary>
    ///                               assoggettamento diritto annuale ? (S/N)  #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string al_cciaaflas { get; set; } = null!;

    /// <summary>
    ///                               importo versato Anno Precedente           #
    /// </summary>
    [Column(TypeName = "money")]
    public decimal al_cciaaverp { get; set; }

    /// <summary>
    ///                               importo versato Anno Corrente               #
    /// </summary>
    [Column(TypeName = "money")]
    public decimal al_cciaaverc { get; set; }

    /// <summary>
    ///                               codice tipo unità locale (TUL)       #  [tabctul]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string al_codtbtul { get; set; } = null!;
}
