using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "mma_tipork", "mma_anno", "mma_serie", "mma_numdoc", "mma_riga", "mma_rigaa")]
[Table("TTFEMOVMAGART")]
public partial class TTFEMOVMAGART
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
    public string mma_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mma_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mma_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int mma_numdoc { get; set; }

    /// <summary>
    /// 2.2.1.1   &lt;NumeroLinea&gt;
    /// </summary>
    [Key]
    public int mma_riga { get; set; }

    /// <summary>
    /// dettaglio riga
    /// </summary>
    [Key]
    public int mma_rigaa { get; set; }

    /// <summary>
    /// 2.2.1.3.1   &lt;CodiceTipo&gt;
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? mma_codarttipo { get; set; }

    /// <summary>
    /// 2.2.1.3.2   &lt;CodiceValore&gt;
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? mma_codart { get; set; }

    /// <summary>
    /// Tipo ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mma_tiporkddt { get; set; }

    /// <summary>
    /// Anno ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    public short mma_annoddt { get; set; }

    /// <summary>
    /// Serie ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mma_serieddt { get; set; }

    /// <summary>
    /// Numero ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    public int mma_numdocddt { get; set; }
}
