using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_prinot
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime pn_datreg { get; set; }

    public int pn_numreg { get; set; }

    public int pn_riga { get; set; }

    public int pn_conto { get; set; }

    public short pn_causale { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_partite { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_darave { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal pn_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_dare { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_avere { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pn_datdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfdoc { get; set; } = null!;

    public int pn_numdoc { get; set; }

    public short pn_annpar { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpar { get; set; } = null!;

    public int pn_numpar { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? pn_descr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_scadenz { get; set; } = null!;

    public short pn_escomp { get; set; }

    public int pn_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_fllg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_flri { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_flst { get; set; } = null!;

    public int pn_contocf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_tregiva { get; set; } = null!;

    public short pn_nregiva { get; set; }

    public short pn_codiva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_aliqiva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_indetr { get; set; }

    public int pn_numpro { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_imponib { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_imponibval { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? pn_tipacq { get; set; }

    public short pn_codvalu { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_impval { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_dareval { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_avereval { get; set; }

    public int pn_codccos { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_ultdesc { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_cambio { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_integr { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime pn_dtcomiva { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pn_dtvaluta { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pn_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pn_datfin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pn_ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string pn_opnome { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_spunta { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_chiusecb { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime pn_dtcomplaf { get; set; }

    public short pn_csriga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_movincp { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_movcron { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? pn_descauc { get; set; }

    public short pn_codstsa { get; set; }

    public short pn_codagr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_flcee { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_flrsm1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_flrsm2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_rivend { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string pn_mista { get; set; } = null!;

    public short pn_codforf { get; set; }

    public short pn_topagr { get; set; }

    public int pn_contodef { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpro { get; set; } = null!;

    public short pn_tipmovr { get; set; }

    public short pn_tipmovc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pn_ieddatregr { get; set; }

    public int pn_iednumregr { get; set; }

    public int pn_iedrigaregr { get; set; }

    public int pn_rigaiva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? pn_tmtipork { get; set; }

    public short pn_tmanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pn_tmserie { get; set; }

    public int pn_tmnumdoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? pn_tmtipreg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_rsmvidim { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? pn_rsmdtvidim { get; set; }

    public short pn_dianno { get; set; }

    public int pn_dinumero { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_nospes { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? pn_notepart { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pn_noca { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? pn_partita2 { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string pn_codseco { get; set; } = null!;

    public short pn_di2anno { get; set; }

    public int pn_di2numero { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_di2importo { get; set; }

    [Column(TypeName = "money")]
    public decimal pn_diimporto { get; set; }

    [Column(TypeName = "money")]
    public decimal? pnc_dare { get; set; }

    [Column(TypeName = "money")]
    public decimal? pnc_avere { get; set; }

    [Column(TypeName = "money")]
    public decimal? pnc_importo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pnc_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pnc_datfin { get; set; }
}
