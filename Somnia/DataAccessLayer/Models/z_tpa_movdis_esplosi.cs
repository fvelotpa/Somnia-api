using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_movdis_esplosi")]
public partial class z_tpa_movdis_esplosi
{
    [Column(TypeName = "decimal(8, 0)")]
    public decimal md_misura3 { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string md_coddb { get; set; } = null!;

    [StringLength(19)]
    [Unicode(false)]
    public string md_codfigli { get; set; } = null!;

    [Column(TypeName = "decimal(11, 5)")]
    public decimal md_quant { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string md_dtinval { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string md_dtfival { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string md_x_spdato01 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string md_x_spdato02 { get; set; } = null!;

    public int? flag { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_x_spdato03 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_x_spdato04 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_x_spdato05 { get; set; }
}
