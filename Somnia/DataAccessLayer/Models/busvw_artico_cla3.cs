using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_artico_cla3
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(17)]
    [Unicode(false)]
    public string ar_codcla3 { get; set; } = null!;

    [StringLength(152)]
    [Unicode(false)]
    public string? ar_descla3 { get; set; }
}
