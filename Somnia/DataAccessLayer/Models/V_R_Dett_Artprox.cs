using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_Dett_Artprox
{
    [StringLength(12)]
    [Unicode(false)]
    public string Codditt { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string apx_codart { get; set; } = null!;

    public double? apx_esist { get; set; }

    public double? apx_prenot { get; set; }

    public double? apx_ordin { get; set; }

    public double? apx_impeg { get; set; }

    public double? apx_giaini { get; set; }

    [Column(TypeName = "money")]
    public decimal? apx_ultcos { get; set; }

    [Column(TypeName = "money")]
    public decimal? apx_ultpre { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? apx_dtulcar { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? apx_dtulsca { get; set; }

    public double? ImpProd { get; set; }

    public double? OrdProd { get; set; }

    public double? OrdFor { get; set; }

    public double? ImpTrasf { get; set; }

    public double? ImpCli { get; set; }

    public double? PMRP { get; set; }
}
