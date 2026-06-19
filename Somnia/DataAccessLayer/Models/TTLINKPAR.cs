using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "ttm_maprogr")]
[Table("TTLINKPAR")]
public partial class TTLINKPAR
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. riga movat collegata
    /// </summary>
    [Key]
    public int ttm_maprogr { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ttm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short ttm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ttm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int ttm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int ttm_riga { get; set; }
}
