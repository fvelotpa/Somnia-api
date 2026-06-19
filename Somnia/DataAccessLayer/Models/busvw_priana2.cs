using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_priana2
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal pa2_progr { get; set; }

    public int pa2_rigarg { get; set; }

    public short pa2_escomp { get; set; }

    public int pa2_conto { get; set; }

    public short pa2_codcena { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string pa2_codcfam { get; set; } = null!;

    public int pa2_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string pa2_subcommeca { get; set; } = null!;

    public int pa2_idwbs { get; set; }

    public short pa2_coddivi { get; set; }

    public int pa2_codstab { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pa2_unmis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pa2_darave { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quant { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_impval { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_impolist { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quantda { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_importoda { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_impvalda { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_impolistda { get; set; }

    public int pa2_idrigacontrop { get; set; }

    public short pa2_codvalu { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_cambio { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pa2_origine { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? pa2_mmtipork { get; set; }

    public short pa2_mmanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pa2_mmserie { get; set; }

    public int pa2_mmnumdoc { get; set; }

    public int pa2_mmriga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pa2_datdoc { get; set; }

    public int pa2_numdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string pa2_alfdoc { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? pa2_datreg { get; set; }

    public int pa2_numreg { get; set; }

    public int pa2_riga { get; set; }

    [Unicode(false)]
    public string? pa2_note { get; set; }

    public int pa2_mastro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pa2_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pa2_datfin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pa2_integr { get; set; } = null!;

    public int pa2_contocg { get; set; }

    public short pa2_codcaca { get; set; }

    public int pa2_lcerigaa { get; set; }

    public int pa2_codattc { get; set; }

    public short pa2_acdriga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quantpr { get; set; }

    public int pa2_idlavmano { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pa2_controllato { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_percprog { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quantstd { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_importostd { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string pa2_codart { get; set; } = null!;

    public short pa2_fase { get; set; }

    public int pa2_codcli { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime pa2_ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string pa2_opnome { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? pa2_mmtiporkt { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string pa2_pmsalcon { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_pmqtadis { get; set; }

    [Column(TypeName = "money")]
    public decimal pa2_pmvaldis { get; set; }

    [Column(TypeName = "money")]
    public decimal? pac_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal? pac_importoda { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pac_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pac_datfin { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? pac_quant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? pac_quantda { get; set; }
}
