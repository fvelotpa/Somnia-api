using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Consumi
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    public short km_magaz { get; set; }

    public short km_anno { get; set; }

    public short km_carscar { get; set; }

    [Column(TypeName = "decimal(38, 9)")]
    public decimal? QTA { get; set; }

    public int? Mese { get; set; }

    [Column(TypeName = "decimal(38, 9)")]
    public decimal? QtaDDT { get; set; }
}
