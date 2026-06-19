using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Articoli_Imballi
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_codalt { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_tipo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ar_unmis { get; set; } = null!;

    public short ar_gruppo { get; set; }

    public short ar_sotgru { get; set; }

    public short ar_controa { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string ar_famprod { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string? alv_codvari { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? alv_valvari { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? alv_desvvar { get; set; }

    public double ar_pesolor { get; set; }

    public double ar_pesonet { get; set; }

    public int ar_forn { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? caf_codarfo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caf_desnote { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_descr1 { get; set; }
}
