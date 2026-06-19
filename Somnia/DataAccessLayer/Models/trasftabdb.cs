using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("trasftabdb")]
public partial class trasftabdb
{
    /// <summary>
    /// Chiave della tabella
    /// </summary>
    [Key]
    public int ts_id { get; set; }

    /// <summary>
    /// Tabella di Business
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ts_tabbus { get; set; } = null!;

    /// <summary>
    /// Descrizione Tabella di Business
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ts_descr { get; set; }

    /// <summary>
    /// Nome tabella su database Datawarehouse
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ts_tabext { get; set; } = null!;

    /// <summary>
    /// S\N, definisce le tabelle standard distribuite da NTS che non è possibile eliminare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ts_standard { get; set; } = null!;

    /// <summary>
    /// Codice ditta (filtro per indicare in quale ditta deve essere esportata la tabella Default * = Tutte le ditte)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string ts_codditt { get; set; } = null!;
}
