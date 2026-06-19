using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_artprox_dett
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    public double? ImpProd { get; set; }

    public double? OrdProd { get; set; }

    public double? OrdFor { get; set; }

    public double? ImpTrasf { get; set; }

    public double? ImpCli { get; set; }

    public double? apx_esist { get; set; }

    public double? apx_prenot { get; set; }

    public double? apx_ordin { get; set; }

    public double? apx_impeg { get; set; }
}
