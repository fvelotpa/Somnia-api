using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_EsamePiano_Ordini
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string ar_unmis { get; set; } = null!;

    public int ar_forn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_descr1 { get; set; }

    public int ar_forn2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_tipork { get; set; } = null!;

    public short mo_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mo_serie { get; set; } = null!;

    public int mo_numord { get; set; }

    public int mo_riga { get; set; }

    public short mo_magaz { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime td_datord { get; set; }

    public int td_conto { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mo_datcons { get; set; }

    public double mo_quant { get; set; }

    public double mo_quaeva { get; set; }

    public double? Qta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    public short mo_annoor { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    public int mo_numordor { get; set; }

    public int? mo_rigaor { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? CodartOr { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mo_datconsor { get; set; }

    [Column(TypeName = "money")]
    public decimal mo_prelist { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oqtipo { get; set; }

    public short mo_oqanno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_oqserie { get; set; }

    public int mo_oqnum { get; set; }

    public int mo_oqriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string td_flevas { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    public double? apx_esist { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desmaga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_flclavo { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_consmrp { get; set; } = null!;
}
