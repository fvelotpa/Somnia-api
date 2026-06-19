using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "al_tipork", "al_anno", "al_serie", "al_numdoc", "al_riga")]
[Table("TTFEALLEGATI")]
public partial class TTFEALLEGATI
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
    public string al_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short al_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string al_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int al_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int al_riga { get; set; }

    /// <summary>
    /// 2.5.1   &lt;NomeAttachment&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? al_nome { get; set; }

    /// <summary>
    /// 2.5.2   &lt;AlgoritmoCompressione&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? al_tipocomp { get; set; }

    /// <summary>
    /// 2.5.3   &lt;FormatoAttachment&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? al_formato { get; set; }

    /// <summary>
    /// 2.5.4   &lt;DescrizioneAttachment&gt;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? al_descr { get; set; }

    /// <summary>
    /// 2.5.5   &lt;Attachment&gt; in base64
    /// </summary>
    [Unicode(false)]
    public string? al_allegato { get; set; }

    /// <summary>
    /// Percorso di storicizzazione del file
    /// </summary>
    [Unicode(false)]
    public string? al_dirstorico { get; set; }

    /// <summary>
    /// Allegati al file di integrazione (FE RSM)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string al_rsmintegr { get; set; } = null!;
}
