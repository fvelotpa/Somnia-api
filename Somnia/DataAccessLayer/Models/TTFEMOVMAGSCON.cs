using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "mms_tipork", "mms_anno", "mms_serie", "mms_numdoc", "mms_riga", "mms_rigaa")]
[Table("TTFEMOVMAGSCON")]
public partial class TTFEMOVMAGSCON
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
    public string mms_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mms_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mms_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int mms_numdoc { get; set; }

    /// <summary>
    /// 2.2.1.1   &lt;NumeroLinea&gt;
    /// </summary>
    [Key]
    public int mms_riga { get; set; }

    /// <summary>
    /// dettaglio riga
    /// </summary>
    [Key]
    public int mms_rigaa { get; set; }

    /// <summary>
    /// 2.2.1.10.1   &lt;Tipo&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mms_tipo { get; set; }

    /// <summary>
    /// 2.2.1.10.2   &lt;Percentuale&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mms_perc { get; set; }

    /// <summary>
    /// 2.2.1.10.3   &lt;Importo&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mms_importo { get; set; }

    /// <summary>
    /// Tipo ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mms_tiporkddt { get; set; }

    /// <summary>
    /// Anno ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    public short mms_annoddt { get; set; }

    /// <summary>
    /// Serie ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mms_serieddt { get; set; }

    /// <summary>
    /// Numero ddt (documento collegato, per collegamento con riga di femovmag per fatt. differite)
    /// </summary>
    public int mms_numdocddt { get; set; }
}
