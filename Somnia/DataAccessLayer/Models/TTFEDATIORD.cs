using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "do_tipork", "do_anno", "do_serie", "do_numdoc", "do_tipotag", "do_riga", "do_rigaa")]
[Table("TTFEDATIORD")]
public partial class TTFEDATIORD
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
    public string do_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short do_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string do_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int do_numdoc { get; set; }

    /// <summary>
    /// O = 2.1.2   &lt;DatiOrdineAcquisto&gt;, C = 2.1.3   &lt;DatiContratto&gt;, V = 2.1.4   &lt;DatiConvenzione&gt;, R = 2.1.5   &lt;DatiRicezione&gt;, F = 2.1.6   &lt;DatiFattureCollegate&gt;
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string do_tipotag { get; set; } = null!;

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int do_riga { get; set; }

    /// <summary>
    /// Contatore riga (progressivo)
    /// </summary>
    [Key]
    public int do_rigaa { get; set; }

    /// <summary>
    /// 2.1.2.1   &lt;RiferimentoNumeroLinea&gt; numeri separati da &quot;;&quot;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? do_rifnum { get; set; }

    /// <summary>
    /// 2.1.2.2   &lt;IdDocumento&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? do_iddoc { get; set; }

    /// <summary>
    /// 2.1.2.3   &lt;Data&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? do_data { get; set; }

    /// <summary>
    /// 2.1.2.4   &lt;NumItem&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? do_numitem { get; set; }

    /// <summary>
    /// 2.1.2.5   &lt;CodiceCommessaConvenzione&gt;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? do_commeca { get; set; }

    /// <summary>
    /// 2.1.2.6   &lt;CodiceCUP&gt;
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? do_cup { get; set; }

    /// <summary>
    /// 2.1.2.7   &lt;CodiceCIG&gt;
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? do_cig { get; set; }
}
