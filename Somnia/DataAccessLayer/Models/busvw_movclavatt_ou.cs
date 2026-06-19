using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_movclavatt_ou
{
    [StringLength(1)]
    [Unicode(false)]
    public string xx_tipo { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string xx_tipocl { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public short km_fase { get; set; }

    public short km_magaz { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string km_tipork { get; set; } = null!;

    public short km_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string km_serie { get; set; } = null!;

    public int km_numdoc { get; set; }

    public int km_riga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    public short km_causale { get; set; }

    public int km_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string km_subcommeca { get; set; } = null!;

    public int mm_commeca2 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca2 { get; set; } = null!;

    public int mm_lotto { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mm_ubicaz { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desint { get; set; }

    [Unicode(false)]
    public string? mm_note { get; set; }

    public int km_conto { get; set; }

    public int tm_coddest { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_annpar { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_alfpar { get; set; } = null!;

    public int tm_numpar { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datpar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mc_intipo { get; set; } = null!;

    public short mc_inanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mc_inserie { get; set; } = null!;

    public int mc_innum { get; set; }

    public int mc_inriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mc_outipo { get; set; } = null!;

    public short mc_ouanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mc_ouserie { get; set; } = null!;

    public int mc_ounum { get; set; }

    public int mc_ouriga { get; set; }

    public int mc_carscar { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mc_incodart { get; set; } = null!;

    public short mc_infase { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_inquant { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mc_oucodart { get; set; } = null!;

    public short mc_oufase { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_ouquant { get; set; }
}
