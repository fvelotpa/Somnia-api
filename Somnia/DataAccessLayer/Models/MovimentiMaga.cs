using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class MovimentiMaga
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
    public string tm_tipork { get; set; } = null!;

    public short tm_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int tm_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_tipobf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flfatt { get; set; } = null!;

    public short tm_codpaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag { get; set; }

    [Column(TypeName = "money")]
    public decimal? imponibile { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string TipoRk_DDT { get; set; } = null!;

    public short Anno_DDT { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Serie_DDT { get; set; } = null!;

    public int NumDoc_DDT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataDoc_DDT { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Riferim_DDT { get; set; }

    public short TipoBF_DDT { get; set; }

    public int mm_riga { get; set; }

    public short mm_magaz { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    public double mm_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_prezzo { get; set; }

    public double mm_scont1 { get; set; }

    public double mm_scont2 { get; set; }

    public double mm_scont3 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? mm_proorig { get; set; }

    public double mm_provv { get; set; }

    public double mm_provv2 { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }
}
