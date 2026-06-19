using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_tipodist", "tt_numdist", "tt_proriga", "codditt")]
[Table("TTSTEL")]
public partial class TTSTEL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipodist { get; set; } = null!;

    [Key]
    public short tt_numdist { get; set; }

    [Key]
    public int tt_proriga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tt_desdist { get; set; }

    public int tt_conto { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? tt_piva { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_ragsoc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_citta { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tt_prov { get; set; }

    public int tt_numdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tt_alfdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tt_datdoc { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_imponib { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_aliq { get; set; }

    public short tt_tm { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_imposta { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_totfat { get; set; }

    public int tt_progfatt { get; set; }

    /// <summary>
    /// Num. doc. ricevuto completo FE
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tt_numdocex { get; set; }
}
