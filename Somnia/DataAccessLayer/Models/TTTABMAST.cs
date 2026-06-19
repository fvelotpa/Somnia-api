using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codpcon", "tb_codmast")]
[Table("TTTABMAST")]
public partial class TTTABMAST
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice Mastro
    /// </summary>
    [Key]
    public int tb_codmast { get; set; }

    /// <summary>
    /// Descrizione Mastro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmast { get; set; }

    /// <summary>
    /// Cod. classe di Contabilita&apos;
    /// </summary>
    public short tb_clasmast { get; set; }

    /// <summary>
    /// Rif. Bilancio Cee dare
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifceed { get; set; }

    /// <summary>
    /// Rif. Bilancio Cee avere
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifceea { get; set; }

    /// <summary>
    /// Rif. Bilancio Riclassificato dare
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifricd { get; set; }

    /// <summary>
    /// Rif. Bilancio Riclassificato avere
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_rifrica { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? tb_dummast { get; set; }

    /// <summary>
    /// Segno normale (dare/avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darave { get; set; } = null!;

    /// <summary>
    /// descr. classe (unbound)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclasm { get; set; }

    /// <summary>
    /// id. del mastro
    /// </summary>
    public short tb_idmastro { get; set; }
}
