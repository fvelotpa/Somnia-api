using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_Tab_Codici_ZEPTER
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int Liv { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string md_coddb { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? caf_codarfo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string md_codfigli { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ar_makebuy { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? Marca { get; set; }
}
