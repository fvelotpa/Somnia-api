using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_artico_cla2
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(11)]
    [Unicode(false)]
    public string ar_codcla2 { get; set; } = null!;

    [StringLength(101)]
    [Unicode(false)]
    public string? ar_descla2 { get; set; }
}
