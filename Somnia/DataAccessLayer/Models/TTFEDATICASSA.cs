using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "cp_tipork", "cp_anno", "cp_serie", "cp_numdoc", "cp_riga")]
[Table("TTFEDATICASSA")]
public partial class TTFEDATICASSA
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
    public string cp_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short cp_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string cp_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int cp_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int cp_riga { get; set; }

    /// <summary>
    /// 2.1.1.7.1   &lt;TipoCassa&gt;
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? cp_tipocassa { get; set; }

    /// <summary>
    /// 2.1.1.7.2   &lt;AlCassa&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cp_alcassa { get; set; }

    /// <summary>
    /// 2.1.1.7.3   &lt;ImportoContributoCassa&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cp_impcontrcassa { get; set; }

    /// <summary>
    /// 2.1.1.7.4   &lt;ImponibileCassa&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cp_impcassa { get; set; }

    /// <summary>
    /// 2.1.1.7.5   &lt;AliquotaIVA&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cp_aliva { get; set; }

    /// <summary>
    /// 2.1.1.7.6   &lt;Ritenuta&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? cp_ritenuta { get; set; }

    /// <summary>
    /// 2.1.1.7.7   &lt;Natura&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? cp_natura { get; set; }

    /// <summary>
    /// 2.1.1.7.8   &lt;RiferimentoAmministrazione&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cp_riferim { get; set; }
}
