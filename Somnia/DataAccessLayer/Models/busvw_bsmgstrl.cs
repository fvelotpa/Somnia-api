using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_bsmgstrl
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int km_conto { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime km_aammgg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    public short km_fase { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string km_tipork { get; set; } = null!;

    public short km_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string km_serie { get; set; } = null!;

    public int km_numdoc { get; set; }

    public int km_riga { get; set; }

    public short km_causale { get; set; }

    public short km_magaz { get; set; }

    public short km_carscar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_flclavo { get; set; } = null!;

    public short tb_giaini { get; set; }

    public short tb_vgiaini { get; set; }

    public short tb_esist { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_perqta { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_numpac { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_numpex { get; set; }

    public short tb_valoriz { get; set; }

    public short tb_vvaloriz { get; set; }
}
