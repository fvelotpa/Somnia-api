using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ico_anno", "ico_serie", "ico_idproj", "ico_vers", "ico_codtcos", "ico_progr")]
public partial class imprevco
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
    public short ico_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ico_serie { get; set; } = null!;

    /// <summary>
    /// ID progetto
    /// </summary>
    [Key]
    public int ico_idproj { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public int ico_vers { get; set; }

    /// <summary>
    /// Codice tipo di costo
    /// </summary>
    [Key]
    public int ico_codtcos { get; set; }

    [Key]
    public int ico_progr { get; set; }

    /// <summary>
    /// Percentuale su totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ico_perc { get; set; }

    /// <summary>
    /// ID univoco riga progetto
    /// </summary>
    public int ico_idriga { get; set; }

    /// <summary>
    /// Totale costo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ico_costo { get; set; }
}
