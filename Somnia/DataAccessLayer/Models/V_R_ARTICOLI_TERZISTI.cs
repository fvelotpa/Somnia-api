using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_ARTICOLI_TERZISTI
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string md_codfigli { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? Pro { get; set; }

    public int? c { get; set; }
}
