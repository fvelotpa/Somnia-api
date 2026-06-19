using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ri_anno", "ri_vers", "ri_id")]
[Table("reginv")]
public partial class reginv
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ri_anno { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public short ri_vers { get; set; }

    /// <summary>
    /// ID riga
    /// </summary>
    [Key]
    public int ri_id { get; set; }

    /// <summary>
    /// Descrizione configurazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ri_descr { get; set; } = null!;

    /// <summary>
    /// Programma per la stampa: BNCGBILC (stampa bilancio), BNMGSTRL (stampa inventario), BNCESTRC (stampa registro cespiti), ...
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ri_progr { get; set; } = null!;

    /// <summary>
    /// Nome controllo di ogni singola maschera
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ri_ctrl { get; set; } = null!;

    /// <summary>
    /// Valore del controllo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ri_value { get; set; } = null!;
}
