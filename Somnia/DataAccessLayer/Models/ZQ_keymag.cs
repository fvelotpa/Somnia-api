using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_keymag")]
public partial class ZQ_keymag
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int km_conto { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    public short km_magaz { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime km_aammgg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string km_tipork { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string km_serie { get; set; } = null!;

    public int km_numdoc { get; set; }

    public int km_riga { get; set; }

    public short km_anno { get; set; }

    public int km_commen { get; set; }

    public int km_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string km_subcommeca { get; set; } = null!;

    public int km_lotto { get; set; }

    public short km_carscar { get; set; }

    public short km_causale { get; set; }

    public short km_fase { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string km_ubicaz { get; set; } = null!;

    public int km_commecap { get; set; }

    public int km_lottop { get; set; }
}
