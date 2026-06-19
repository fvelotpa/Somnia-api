using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Regole di attivazione istanze di processo workflow
/// </summary>
[Table("wfregatt")]
public partial class wfregatt
{
    /// <summary>
    /// Codice Regola
    /// </summary>
    [Key]
    public int wfr_idregatt { get; set; }

    /// <summary>
    /// Descrizione Regola
    /// </summary>
    [StringLength(250)]
    [Unicode(false)]
    public string? wfr_descrizione { get; set; }

    /// <summary>
    /// Codice Tipologia Oggetto Gestionale (WFTIPOGG)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string wfr_tipogg { get; set; } = null!;

    /// <summary>
    /// ID Modello di Processo (WFMPROCES)
    /// </summary>
    public int wfr_idmproces { get; set; }

    /// <summary>
    /// Tipo Record
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string wfr_tipork { get; set; } = null!;

    /// <summary>
    /// Condizioni da verificare
    /// </summary>
    [Unicode(false)]
    public string? wfr_condizioni { get; set; }

    /// <summary>
    /// Stato della regola (&apos;S&apos;=Attiva, &apos;N&apos;=Non Attiva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string wfr_stato { get; set; } = null!;

    /// <summary>
    /// Procedura da eseguire (PROCED)
    /// </summary>
    public int wfr_proced { get; set; }
}
