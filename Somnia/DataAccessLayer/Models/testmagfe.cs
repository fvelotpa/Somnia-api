using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati aggiuntivi testata fattura elettronica
/// </summary>
[PrimaryKey("codditt", "tm_tipork", "tm_anno", "tm_serie", "tm_numdoc", "tm_datregpn", "tm_numregpn")]
[Table("testmagfe")]
public partial class testmagfe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int tm_numdoc { get; set; }

    /// <summary>
    /// Progressivo invio fattura elettronica
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tm_idinvio { get; set; } = null!;

    /// <summary>
    /// nome file fattura elettronica
    /// </summary>
    [StringLength(255)]
    public string tm_nomefile { get; set; } = null!;

    /// <summary>
    /// Data/ ora ultima creazione file
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_ultagg { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tm_opnome { get; set; } = null!;

    /// <summary>
    /// MD5 del file fattura elettronica
    /// </summary>
    [StringLength(255)]
    public string tm_md5 { get; set; } = null!;

    /// <summary>
    /// Data registrazione prinot
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tm_datregpn { get; set; }

    /// <summary>
    /// Numero registrazione prinot
    /// </summary>
    [Key]
    public int tm_numregpn { get; set; }
}
