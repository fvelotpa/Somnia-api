using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_fetestmag_prinot
{
    public int xx_vers { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    public short tm_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int tm_numdoc { get; set; }

    public int tm_conto { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tm_numerodoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datadoc { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tm_tipodoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string xx_esistecont { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? pn_tregiva { get; set; }

    public int? pn_nregiva { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pn_datreg { get; set; }

    public int? pn_numreg { get; set; }

    public int? pn_annpar { get; set; }

    public int? pn_numpar { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pn_alfpar { get; set; }

    public int? pn_numdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pn_alfdoc { get; set; }

    public int? pn_numpro { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pn_alfpro { get; set; }
}
