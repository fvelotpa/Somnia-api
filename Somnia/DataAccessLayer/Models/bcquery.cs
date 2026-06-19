using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Query personalizzate per BUSCONV
/// </summary>
[PrimaryKey("bq_type", "bq_major", "bq_minor", "bq_pers", "bq_time", "bq_table", "bq_progr")]
[Table("bcquery")]
public partial class bcquery
{
    /// <summary>
    /// Tipo database (Access, SQLServer, Oracle, ...)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string bq_type { get; set; } = null!;

    /// <summary>
    /// Major release
    /// </summary>
    [Key]
    public short bq_major { get; set; }

    /// <summary>
    /// Minor release
    /// </summary>
    [Key]
    public short bq_minor { get; set; }

    /// <summary>
    /// Revision release (a,b, ...)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string bq_pers { get; set; } = null!;

    /// <summary>
    /// Momento di esecuzione della query (-2=Prima di aver convertito la struttura del database, -1=Dopo la conversione della struttura del database ma prima di ricreare indici e chiave primarie, 0=Subito dopo l&apos;esecuzione delle query con bq_time a -1 , 1=Dopo la ricrezione degli indici e chiavi primarie, 2=Dopo l&apos;aggiornamento\creazione delle stored procedure)
    /// </summary>
    [Key]
    public short bq_time { get; set; }

    /// <summary>
    /// Nome tabella da convertire
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string bq_table { get; set; } = null!;

    /// <summary>
    /// Progressivo di query da lanciare
    /// </summary>
    [Key]
    public int bq_progr { get; set; }

    /// <summary>
    /// Testo della query
    /// </summary>
    [Unicode(false)]
    public string? bq_query { get; set; }

    /// <summary>
    /// Ignora errori eventulmente generati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? bq_ignerror { get; set; }

    /// <summary>
    /// prodotto (Business, Comune, ecc)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string bq_sw { get; set; } = null!;

    /// <summary>
    /// minor release  db framework compatibile
    /// </summary>
    public short bq_minorc { get; set; }
}
