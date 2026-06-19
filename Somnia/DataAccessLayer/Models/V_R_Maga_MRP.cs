using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_Maga_MRP
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ap_codart { get; set; } = null!;

    public double? Esist { get; set; }

    public double? Prenot { get; set; }

    public double? Ordin { get; set; }

    public double? Imp { get; set; }

    public short ap_magaz { get; set; }
}
