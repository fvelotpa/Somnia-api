using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi contabili/studi per esercizio
/// </summary>
[PrimaryKey("codditt", "ae_numesco")]
[Table("anaditace")]
public partial class anaditace
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero esercizio contabile
    /// </summary>
    [Key]
    public short ae_numesco { get; set; }

    /// <summary>
    /// Studi/Parametri:tipo assogettamento : E=escluso / P=parametri / G=GERICO / S=GERICO AS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_stutpass { get; set; } = null!;

    /// <summary>
    ///                         se tipo ass.=E : causa esclusione (1,2,3,4,5)
    /// </summary>
    public short? ae_stutpesc { get; set; }

    /// <summary>
    ///                         se tipo ass.=S : causa esclusione (1=S1/2=S2/N=no)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_stutpeas { get; set; } = null!;

    /// <summary>
    ///                         modalità richiesta dettagli luoghi/attività : A_nalitica / S_intetica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_stutpinp { get; set; } = null!;
}
