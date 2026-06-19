using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "rf_anno", "rf_vers", "rf_ordin")]
[Table("reginvfile")]
public partial class reginvfile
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
    public short rf_anno { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public short rf_vers { get; set; }

    /// <summary>
    /// Ordinamento nella stampa
    /// </summary>
    [Key]
    public short rf_ordin { get; set; }

    /// <summary>
    /// Tipo stampa: da programma o da file specifico
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string rf_tipo { get; set; } = null!;

    /// <summary>
    /// Nome file di origine
    /// </summary>
    [StringLength(255)]
    public string rf_file { get; set; } = null!;

    /// <summary>
    /// Nome file di destinazione 
    /// </summary>
    [StringLength(255)]
    public string rf_filedest { get; set; } = null!;
}
