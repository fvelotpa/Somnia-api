using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "cb_codbanc", "cb_causale", "codditt")]
[Table("TTCONDBAN")]
public partial class TTCONDBAN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice banca
    /// </summary>
    [Key]
    public short cb_codbanc { get; set; }

    /// <summary>
    /// Cod.causale contabile
    /// </summary>
    [Key]
    public short cb_causale { get; set; }

    /// <summary>
    /// Addebito spese per operazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cb_addspop { get; set; } = null!;

    /// <summary>
    /// Importo spesa operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cb_spesaop { get; set; }

    /// <summary>
    /// Avanti/indoetro valuta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cb_avaind { get; set; } = null!;

    /// <summary>
    /// Giorni valuta applicati
    /// </summary>
    public short cb_ggvalu { get; set; }

    /// <summary>
    /// Valuta fissa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cb_valfiss { get; set; } = null!;

    /// <summary>
    /// Importo bolli su operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cb_impboll { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? cb_descauc { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? cb_desbanc { get; set; }
}
