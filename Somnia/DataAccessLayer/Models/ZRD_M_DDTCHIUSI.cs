using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "M_Anno", "M_DatDoc", "M_TipoRk", "M_NumDoc", "M_Serie")]
[Table("ZRD_M_DDTCHIUSI")]
public partial class ZRD_M_DDTCHIUSI
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ID { get; set; } = null!;

    [Key]
    public int M_Anno { get; set; }

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime M_DatDoc { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string M_TipoRk { get; set; } = null!;

    [Key]
    public int M_NumDoc { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string M_Serie { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? M_riferim { get; set; }

    public short? M_Tipobf { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? M_destpbf { get; set; }

    public int? M_Riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? M_codart { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? M_Quant { get; set; }

    public int? mm_clanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_cltipo { get; set; }

    public int? mm_clnum { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mm_clserie { get; set; }

    public int? mm_clriga { get; set; }
}
