using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Consumi_old
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    public short km_magaz { get; set; }

    public short km_anno { get; set; }

    public short km_carscar { get; set; }

    public double? QTA { get; set; }

    public int? Mese { get; set; }
}
