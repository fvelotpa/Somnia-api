using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tc_tsid", "tc_id")]
[Table("trasfcoldb")]
public partial class trasfcoldb
{
    /// <summary>
    /// Riferimento chiave TRASFTABDB
    /// </summary>
    [Key]
    public int tc_tsid { get; set; }

    /// <summary>
    /// Chiave della tabella
    /// </summary>
    [Key]
    public int tc_id { get; set; }

    /// <summary>
    /// Nome colonna sul database di Business
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tc_colbus { get; set; } = null!;

    /// <summary>
    /// Descrizione Colonna di Business
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tc_descr { get; set; }

    /// <summary>
    /// Nome colonna su database di Datawarehouse
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tc_colext { get; set; } = null!;

    /// <summary>
    /// S\N, definisce le tabelle standard distribuite da NTS che non è possibile eliminare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_standard { get; set; } = null!;

    /// <summary>
    /// Codice ditta (filtro per indicare in quale ditta deve essere esportato il campo Default * = Tutte le ditte)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tc_codditt { get; set; } = null!;

    /// <summary>
    /// Codice ditta (filtro per indicare in quale ditta deve essere esportato il campo Default * = Tutte le ditte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tc_isprimarykey { get; set; } = null!;
}
