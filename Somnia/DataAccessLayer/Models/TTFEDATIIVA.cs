using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "ri_tipork", "ri_anno", "ri_serie", "ri_numdoc", "ri_riga")]
[Table("TTFEDATIIVA")]
public partial class TTFEDATIIVA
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
    public string ri_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ri_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ri_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int ri_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int ri_riga { get; set; }

    /// <summary>
    /// 2.2.2.1   &lt;AliquotaIVA&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ri_aliq { get; set; }

    /// <summary>
    /// 2.2.2.2   &lt;Natura&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? ri_natura { get; set; }

    /// <summary>
    /// 2.2.2.3   &lt;SpeseAccessorie&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ri_speacc { get; set; }

    /// <summary>
    /// 2.2.2.4   &lt;Arrotondamento&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ri_arrotond { get; set; }

    /// <summary>
    /// 2.2.2.5   &lt;ImponibileImporto&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ri_imponib { get; set; }

    /// <summary>
    /// 2.2.2.1   2.2.2.6   &lt;Imposta&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ri_iva { get; set; }

    /// <summary>
    /// 2.2.2.7   &lt;EsigibilitaIVA&gt;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ri_esigib { get; set; }

    /// <summary>
    /// 2.2.2.8   &lt;RiferimentoNormativo&gt;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ri_rifnorm { get; set; }

    /// <summary>
    /// Codice Iva Business (movmag.mm_codiva)
    /// </summary>
    public short ri_codivabus { get; set; }
}
