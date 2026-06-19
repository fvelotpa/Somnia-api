using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_DBCENT_ANAG
{
    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string DescIta { get; set; } = null!;

    [StringLength(80)]
    [Unicode(false)]
    public string? zDescIng { get; set; }

    [StringLength(5)]
    public string CodCli { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string Alias { get; set; } = null!;
}
