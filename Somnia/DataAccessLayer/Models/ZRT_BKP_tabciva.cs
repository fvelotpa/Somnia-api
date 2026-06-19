using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRT_BKP_tabciva")]
public partial class ZRT_BKP_tabciva
{
    public short tb_codciva { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desciva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliq { get; set; }

    public short tb_tipiva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_inded { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqmono { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipel { get; set; } = null!;

    public short tb_codtpel { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string tb_tipacq { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tb_monofissa { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desest { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percomp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_volaff { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_espror { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp11 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp12 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp21 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp22 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpaggpl { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_art73t { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_aliqdetr { get; set; } = null!;

    public short tb_codindetr { get; set; }

    public short tb_coddetr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_aliqagr { get; set; } = null!;

    public short tb_codagr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_art838 { get; set; } = null!;

    public short tb_codteor { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_passint { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_rilanven { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_rilanacq { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_estrdat1 { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_estrdat2 { get; set; }

    public short tb_mvcodiva { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codcivaal { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_nocalcint { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_ultdetr { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime tb_idatini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_idatfin { get; set; }

    public short tb_codcovgd { get; set; }

    public short tb_codcovga { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string? tb_codstr1 { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string? tb_codstr2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_revcharge { get; set; } = null!;

    public short tb_reparto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_art15 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string? tb_natura { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tb_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_ivarid { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codex { get; set; }

    public short tb_codivarc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_obsoleto { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? Obsoleto { get; set; }
}
