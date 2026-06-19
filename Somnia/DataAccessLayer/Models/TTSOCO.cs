using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "md_coddb", "md_riga", "codditt")]
[Table("TTSOCO")]
public partial class TTSOCO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string md_coddb { get; set; } = null!;

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_riga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime md_dtinval { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime md_dtfival { get; set; }

    public int md_lottoin { get; set; }

    public int md_lottofi { get; set; }

    public int md_commeca { get; set; }

    public int? md_coclie { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_tipofigl { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string md_codfigli { get; set; } = null!;

    public int md_commessa { get; set; }

    public int md_cliente { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_tipofiglio { get; set; }

    /// <summary>
    /// fase ass. al figlio (solo per figli gest. a fasi)
    /// </summary>
    public short md_fasefigli { get; set; }

    /// <summary>
    /// Valido dalla versione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string md_davers { get; set; } = null!;

    /// <summary>
    /// Valido fino alla versione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string md_avers { get; set; } = null!;
}
