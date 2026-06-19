using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_anagra_cla4
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int an_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_tipo { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla4 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? an_descla4 { get; set; }
}
