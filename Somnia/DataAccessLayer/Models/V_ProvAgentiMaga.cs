using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_ProvAgentiMaga
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string an_descr1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string TpRk_DDT { get; set; } = null!;

    public short Anno_DDT { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Se_DDT { get; set; } = null!;

    public int NumDoc_DDT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Data_DDT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? DataIniz_Trasp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string TipoRk_Fat { get; set; } = null!;

    public short Anno_Fat { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Se_Fat { get; set; } = null!;

    public int Num_Fat { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Data_Fat { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_tipobf { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destpbf { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tm_porto { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desport { get; set; }

    [Column(TypeName = "money")]
    public decimal? imponibile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_ump { get; set; } = null!;

    public double? Quant { get; set; }

    [Column(TypeName = "money")]
    public decimal? mm_valore { get; set; }

    public short tm_codagen { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descage { get; set; }

    public double? Prov { get; set; }

    public double? ValProv { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_despaga { get; set; }
}
