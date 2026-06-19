using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_barcode
{
    public byte[]? ts { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string bc_codart { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? bc_datins { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string bc_code { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? bc_unmis { get; set; }

    public double bc_quant { get; set; }

    public int bc_orins { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? bc_datagg { get; set; }

    public int bc_oragg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string bc_tipo { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string? bc_tagl { get; set; }

    public short bc_fase { get; set; }
}
