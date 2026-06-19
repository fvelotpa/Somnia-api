using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "dd_tipork", "dd_anno", "dd_serie", "dd_numdoc", "dd_riga", "dd_rigaa")]
[Table("TTFEDATIDDT")]
public partial class TTFEDATIDDT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string dd_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short dd_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string dd_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int dd_numdoc { get; set; }

    /// <summary>
    /// Progressivo riga (per non avere duplicazione chiave: tipork/anno/serie/numdoc sono quelli della fatt. differita)
    /// </summary>
    [Key]
    public int dd_riga { get; set; }

    /// <summary>
    /// Contatore riga (progressivo)
    /// </summary>
    [Key]
    public int dd_rigaa { get; set; }

    /// <summary>
    /// 2.1.8.1   &lt;NumeroDDT&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? dd_num { get; set; }

    /// <summary>
    /// 2.1.8.2   &lt;DataDDT&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dd_data { get; set; }

    /// <summary>
    /// 2.1.8.3   &lt;RiferimentoNumeroLinea&gt; numeri separati da &quot;;&quot;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? dd_rifnum { get; set; }
}
