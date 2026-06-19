using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "rt_tipork", "rt_anno", "rt_serie", "rt_numdoc", "rt_riga")]
[Table("TTFEDATIRIT")]
public partial class TTFEDATIRIT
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
    public string rt_tipork { get; set; } = null!;

    /// <summary>
    /// Anno documento
    /// </summary>
    [Key]
    public short rt_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string rt_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int rt_numdoc { get; set; }

    /// <summary>
    /// ID record
    /// </summary>
    [Key]
    public int rt_riga { get; set; }

    /// <summary>
    /// Tipo ritenuta
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? rt_tiporit { get; set; }

    /// <summary>
    /// Importo ritenuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rt_imprit { get; set; }

    /// <summary>
    /// Aliquota ritenuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rt_aliqrit { get; set; }

    /// <summary>
    /// Causale pagamento
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? rt_causpag { get; set; }
}
