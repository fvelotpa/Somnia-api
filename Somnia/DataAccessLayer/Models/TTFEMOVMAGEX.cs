using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "mme_tipork", "mme_anno", "mme_serie", "mme_numdoc", "mme_riga", "mme_rigaa")]
[Table("TTFEMOVMAGEX")]
public partial class TTFEMOVMAGEX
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
    public string mme_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mme_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mme_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int mme_numdoc { get; set; }

    /// <summary>
    /// 2.2.1.1   &lt;NumeroLinea&gt;
    /// </summary>
    [Key]
    public int mme_riga { get; set; }

    /// <summary>
    /// dettaglio riga
    /// </summary>
    [Key]
    public int mme_rigaa { get; set; }

    /// <summary>
    /// 2.2.1.16.1   &lt;TipoDato&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mme_tipo { get; set; }

    /// <summary>
    /// 2.2.1.16.2   &lt;RiferimentoTesto&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? mme_str { get; set; }

    /// <summary>
    /// 2.2.1.16.3   &lt;RiferimentoNumero&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mme_num { get; set; }

    /// <summary>
    /// 2.2.1.16.4   &lt;RiferimentoData&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mme_data { get; set; }

    /// <summary>
    /// Tipo ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mme_tiporkddt { get; set; }

    /// <summary>
    /// Anno ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    public short mme_annoddt { get; set; }

    /// <summary>
    /// Serie ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mme_serieddt { get; set; }

    /// <summary>
    /// Numero ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    public int mme_numdocddt { get; set; }
}
