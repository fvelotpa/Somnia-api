using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "rf_tipork", "rf_anno", "rf_serie", "rf_numdoc", "rf_riga")]
[Table("TTFEDATIMONOF")]
public partial class TTFEDATIMONOF
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// ID elaborazione
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string rf_tipork { get; set; } = null!;

    /// <summary>
    /// Anno documento
    /// </summary>
    [Key]
    public short rf_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string rf_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int rf_numdoc { get; set; }

    /// <summary>
    /// Progressivo riga
    /// </summary>
    [Key]
    public int rf_riga { get; set; }

    /// <summary>
    /// Tipo merce
    /// </summary>
    public short rf_tipomerce { get; set; }

    /// <summary>
    /// Aliquota monofase
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rf_aliqmonof { get; set; }

    /// <summary>
    /// Imponibile monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rf_imponib { get; set; }

    /// <summary>
    /// Imposta monofase
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rf_imposta { get; set; }
}
